using Kundportal.Http;

namespace Kundportal.Web;

public static class Program
{
    public static void Main(string[] args) => CreateApp(args).Run();

    public static WebApplication CreateApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.AddJsonConsole(options =>
        {
            options.TimestampFormat = "O";
            options.UseUtcTimestamp = true;
        });

        builder.Services.AddHealthChecks();

        builder.Services.AddHttpClient("Api", client =>
        {
            client.BaseAddress = new Uri(
                builder.Configuration["Api:BaseUrl"]
                ?? "http://localhost:5092");

            client.Timeout = TimeSpan.FromSeconds(5);
        });

        var app = builder.Build();

        app.UseRouting();
        app.UseMiddleware<RequestLoggingMiddleware>("Kundportal.Web");

        app.MapHealthChecks("/health");

        app.MapGet("/health/api", async (
            IHttpClientFactory factory,
            CancellationToken ct) =>
        {
            using var client = factory.CreateClient("Api");

            try
            {
                using var response = await client.GetAsync("/health", ct);

                if (response.IsSuccessStatusCode &&
                    await response.Content.ReadAsStringAsync(ct) == "Healthy")
                {
                    return Results.Text("API: Healthy");
                }
            }
            catch (HttpRequestException) { }
            catch (OperationCanceledException)
                when (!ct.IsCancellationRequested) { }

            return Results.StatusCode(503);
        });

        return app;
    }
}
