using System.Diagnostics;
using ContactsService.Presentation.Models;

namespace ContactsService.Presentation.Middlewares;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment environment)
{
    private const int ClientClosedRequest = 499;
    private const string BadRequestMessage = "درخواست نامعتبر است.";
    private const string UnexpectedMessage = "خطای غیرمنتظره‌ای رخ داد.";

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Request {Path} canceled by the client", context.Request.Path);
            if (!context.Response.HasStarted)
                context.Response.StatusCode = ClientClosedRequest;
        }
        catch (BadHttpRequestException ex)
        {
            logger.LogWarning(ex, "Bad request for {Path}", context.Request.Path);
            await WriteError(context, ex.StatusCode, BadRequestMessage);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Path} | TraceId={TraceId}", context.Request.Path, Activity.Current?.TraceId);

            var detail = environment.IsDevelopment() ? ex.Message : UnexpectedMessage;
            await WriteError(context, StatusCodes.Status500InternalServerError, UnexpectedMessage, detail);
        }
    }

    private static async Task WriteError(HttpContext context, int statusCode, string message, string? detail = null)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message, [detail ?? message]));
    }
}