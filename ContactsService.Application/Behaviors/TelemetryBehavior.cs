using System.Diagnostics;
using ContactsService.Application.Diagnostics;
using ContactsService.Domain.Abstractions;
using MediatR;

namespace ContactsService.Application.Behaviors;

public sealed class TelemetryBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var name = typeof(TRequest).Name;
        using var activity = ApplicationDiagnostics.ActivitySource.StartActivity(name);
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await next();
            stopwatch.Stop();

            var outcome = response is Result { IsFailure: true } ? "failure" : "success";
            Record(name, outcome, stopwatch.Elapsed.TotalMilliseconds);
            activity?.SetTag("request.outcome", outcome);

            return response;
        }
        catch
        {
            stopwatch.Stop();
            Record(name, "error", stopwatch.Elapsed.TotalMilliseconds);
            activity?.SetStatus(ActivityStatusCode.Error);
            throw;
        }
    }

    private static void Record(string request, string outcome, double elapsedMs)
    {
        ApplicationDiagnostics.RequestsTotal.Add(1,
            new KeyValuePair<string, object?>("request", request),
            new KeyValuePair<string, object?>("outcome", outcome));

        ApplicationDiagnostics.RequestDuration.Record(elapsedMs,
            new KeyValuePair<string, object?>("request", request));
    }
}