using System.Diagnostics;
using ContactsService.Domain.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ContactsService.Application.Behaviors;
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger, IOptions<PipelineOptions> options)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly long _slowThresholdMs = options.Value.SlowRequestThresholdMs;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("[{Request}] Start", name);

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var response = await next();
            stopwatch.Stop();

            if (response is Result { IsFailure: true } failed)
                logger.LogWarning("[{Request}] Failure | Code={Code} | Duration={Elapsed}ms", name, failed.Error.Code, stopwatch.ElapsedMilliseconds);
            else
                logger.LogInformation("[{Request}] Success | Duration={Elapsed}ms", name, stopwatch.ElapsedMilliseconds);

            if (stopwatch.ElapsedMilliseconds > _slowThresholdMs)
                logger.LogWarning("[{Request}] [SLOW] Duration={Elapsed}ms", name, stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            logger.LogError(ex, "[{Request}] Error | Duration={Elapsed}ms", name, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}