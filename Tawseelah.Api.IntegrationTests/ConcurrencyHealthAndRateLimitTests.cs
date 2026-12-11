using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tawseelah.Domain.Entities;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Api.IntegrationTests;

[Collection(ApiTestCollection.Name)]
public sealed class ConcurrencyHealthAndRateLimitTests(ApiTestFixture fixture)
{
    [Fact]
    public async Task Concurrent_wallet_deductions_return_one_conflict_instead_of_lost_update()
    {
        var actors = await fixture.CreateActorsAsync(walletBalance: 10m);
        using var client = fixture.CreateClient("Rider", actors.RiderId);
        fixture.SaveBarrier.Arm(2);

        try
        {
            var first = client.PostAsJsonAsync(
                $"/api/riders/{actors.RiderId}/wallet/deduct-funds",
                new { amount = 8m });
            var second = client.PostAsJsonAsync(
                $"/api/riders/{actors.RiderId}/wallet/deduct-funds",
                new { amount = 8m });
            var responses = await Task.WhenAll(first, second);

            Assert.Equal(1, responses.Count(response => response.StatusCode == HttpStatusCode.OK));
            Assert.Equal(1, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
            var conflict = responses.Single(response => response.StatusCode == HttpStatusCode.Conflict);
            using var problem = await JsonDocument.ParseAsync(await conflict.Content.ReadAsStreamAsync());
            Assert.Equal(409, problem.RootElement.GetProperty("status").GetInt32());
        }
        finally
        {
            fixture.SaveBarrier.Disarm();
        }
    }

    [Fact]
    public async Task Health_check_reports_healthy_with_test_postgres()
    {
        var response = await fixture.Client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", (await response.Content.ReadAsStringAsync()).Trim());
    }

    [Fact]
    public async Task Development_token_endpoint_enforces_auth_rate_limit()
    {
        var client = fixture.Client;
        var statuses = new List<HttpStatusCode>();
        for (var index = 0; index < 6; index++)
        {
            var response = await client.PostAsJsonAsync(
                "/api/auth/dev-token",
                new { userId = TestActors.AdminId, role = "Admin" });
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(5, statuses.Count(status => status == HttpStatusCode.OK));
        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[^1]);
    }
}
