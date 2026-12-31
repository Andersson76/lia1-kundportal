using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace Kundportal.Http;

public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger,
    string service)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        // Log the route template, never the incoming URL or query string.
        var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText
                    ?? "(unmatched)";
        int? failure = null;

        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            failure = 499; // Client disconnected. Used only in the log.
            throw;
        }
        catch
        {
            failure = 500;
            throw;
        }
        finally
        {
            var status = context.Response.HasStarted
                ? context.Response.StatusCode
                : failure ?? context.Response.StatusCode;
            var level = failure == 500 || status >= 500 ? LogLevel.Error
                : failure == 499 || status >= 400 ? LogLevel.Warning
                : LogLevel.Information;

            logger.Log(level,
                "{Service} {Method} {Route} {StatusCode} {DurationMs} ms TraceId={TraceId}",
                service, context.Request.Method, route, status,
                Math.Round(Stopwatch.GetElapsedTime(started).TotalMilliseconds, 3), traceId);
        }
    }
}
