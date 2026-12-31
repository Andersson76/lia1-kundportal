using Kundportal.Http;

namespace Kundportal.Api;

public static class Program
{
    public static void Main(string[] args)
        => CreateApp(args).Run();

    public static WebApplication CreateApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.AddJsonConsole(options =>
        {
            options.TimestampFormat = "O";
            options.UseUtcTimestamp = true;
        });

        builder.Services.AddHealthChecks();

        var app = builder.Build();

        app.UseRouting();
        app.UseMiddleware<RequestLoggingMiddleware>("Kundportal.Api");

        app.MapHealthChecks("/health");

        return app;
    }
}
