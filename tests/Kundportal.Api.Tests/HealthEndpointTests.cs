using System.Net;
using Xunit;

namespace Kundportal.Api.Tests;

public class HealthEndpointTests
{
    [Fact]
    public async Task GetHealthReturnsOkAndHealthy()
    {
        await using var app = Program.CreateApp(
            ["--urls", "http://127.0.0.1:0"]
        );

        await app.StartAsync();

        try
        {
            using var client = new HttpClient
            {
                BaseAddress = new Uri(Assert.Single(app.Urls))
            };

            using var response = await client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            Assert.Equal(
                "Healthy",
                await response.Content.ReadAsStringAsync()
            );
        }
        finally
        {
            await app.StopAsync();
        }
    }
}
