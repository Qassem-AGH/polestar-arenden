using System.Net;
using System.Net.Http.Json;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

public class StatsEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Stats_AsTeamLeader_CountsDecidedCase()
    {
        // Erik skickar in ett ärende och Sara godkänner det.
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var createResponse = await erik.PostAsJsonAsync("/api/cases", new CreateCaseRequest
        {
            Vin = "ABCDE12345FGH6789",
            CarModel = "Polestar 2",
            Mileage = 45000,
            FaultType = "Batteri",
            FaultDescription = "Test",
            EstimatedCost = 14500m,
            ProposedType = CaseTypes.Warranty,
            Submit = true,
        });
        var created = await createResponse.Content.ReadFromJsonAsync<CaseDto>();

        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var decisionResponse = await sara.PostAsJsonAsync($"/api/cases/{created!.Id}/decision", new DecisionRequest
        {
            Outcome = DecisionOutcomes.Approved,
            Type = CaseTypes.Warranty,
            Motivation = "Motivering för testet.",
        });
        decisionResponse.EnsureSuccessStatusCode();

        var johan = await factory.CreateClientForAsync(TestUsers.Johan);
        var stats = await johan.GetFromJsonAsync<StatsDto>("/api/stats");

        Assert.Equal(1, stats!.DecidedCount);
        Assert.Equal(100, stats.PercentWithinTarget);
    }

    [Fact]
    public async Task Stats_AsHandler_Returns403()
    {
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);

        var response = await sara.GetAsync("/api/stats");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Stats_AsWorkshopAdvisor_Returns403()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await erik.GetAsync("/api/stats");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Stats_WithoutToken_Returns401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/stats");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}