using System.Diagnostics;
using Kundportal.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Kundportal.Web.Tests;

public class RequestLoggingTests
{
    [Theory]
    [InlineData(200, LogLevel.Information)]
    [InlineData(404, LogLevel.Warning)]
    [InlineData(503, LogLevel.Error)]
    public async Task LogsFieldsWithoutPrivateValues(int status, LogLevel level)
    {
        using var activity = new Activity("request").Start();
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/customers/private-id";
        context.Request.QueryString = new QueryString("?key=private-value");
        context.Request.Headers.Authorization = "Bearer private-token";
        if (status != 404)
            context.SetEndpoint(new RouteEndpoint(_ => Task.CompletedTask,
                RoutePatternFactory.Parse("/customers/{id}"), 0, null, "customer"));

        var log = new Capture();
        var middleware = new RequestLoggingMiddleware(ctx =>
        {
            ctx.Response.StatusCode = status;
            return Task.CompletedTask;
        }, log, "Kundportal.Web");

        await middleware.InvokeAsync(context);

        var fields = Assert.Single(log.Entries);
        Assert.Equal(level, log.Level);
        Assert.Equal("Kundportal.Web", fields["Service"]);
        Assert.Equal("GET", fields["Method"]);
        Assert.Equal(status == 404 ? "(unmatched)" : "/customers/{id}", fields["Route"]);
        Assert.Equal(status, fields["StatusCode"]);
        Assert.Equal(activity.TraceId.ToString(), fields["TraceId"]);
        Assert.True(Assert.IsType<double>(fields["DurationMs"]) >= 0);
        Assert.DoesNotContain("private-", string.Join(" ", fields.Values));
    }

    [Fact]
    public async Task LogsFailureAndRethrows()
    {
        var log = new Capture();
        var failure = new InvalidOperationException("private-message");
        var middleware = new RequestLoggingMiddleware(_ => throw failure, log, "Kundportal.Api");
        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(new DefaultHttpContext()));
        Assert.Same(failure, thrown);
        var fields = Assert.Single(log.Entries);
        Assert.Equal(500, fields["StatusCode"]);
        Assert.Equal(LogLevel.Error, log.Level);
        Assert.DoesNotContain("private-message", string.Join(" ", fields.Values));
    }

    private sealed class Capture : ILogger<RequestLoggingMiddleware>
    {
        public List<Dictionary<string, object?>> Entries { get; } = [];
        public LogLevel Level { get; private set; }
        public bool IsEnabled(LogLevel level) => true;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public void Log<TState>(LogLevel level, EventId id, TState state,
            Exception? error, Func<TState, Exception?, string> formatter)
        {
            Level = level;
            var pairs = Assert.IsAssignableFrom<IEnumerable<KeyValuePair<string, object?>>>(state);
            Entries.Add(pairs.ToDictionary(p => p.Key, p => p.Value));
        }
    }
}
