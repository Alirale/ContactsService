using ContactsService.Application.Common;
using ContactsService.Domain.Abstractions;
using FluentValidation;
using MediatR;

namespace ContactsService.Application.Behaviors;
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var failures = (await Task.WhenAll(validators.Select(validator => validator.ValidateAsync(context, ct))))
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count == 0)
            return await next();

        var fieldErrors = failures
            .Select(failure => new ValidationFieldError(failure.PropertyName.Replace("Request.", string.Empty), failure.ErrorMessage))
            .ToList();

        return CreateValidationFailure(fieldErrors);
    }

    private static TResponse CreateValidationFailure(IReadOnlyList<ValidationFieldError> fieldErrors)
    {
        var error = new Error("Validation", string.Join(" | ", fieldErrors.Select(fieldError => fieldError.Message)));

        if (typeof(TResponse) == typeof(Result))
            return (TResponse)Result.Failure(error);

        var valueType = typeof(TResponse).GetGenericArguments()[0];
        var failure = typeof(Result)
            .GetMethods()
            .First(method => method is { Name: nameof(Result.Failure), IsGenericMethod: true })
            .MakeGenericMethod(valueType)
            .Invoke(null, [error])!;

        return (TResponse)failure;
    }
}
