using System.Net;
using System.Net.Http.Json;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

public class QueueEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task CreateCaseAsync(HttpClient client, bool carAtWorkshop, bool submit = true)
    {
        var request = new CreateCaseRequest
        {
            Vin = "ABCDE12345FGH6789",
            CarModel = "Polestar 2",
            Mileage = 45000,
            FaultType = "Batteri",
            FaultDescription = "Test",
            EstimatedCost = 14500m,
            ProposedType = CaseTypes.Warranty,
            CarAtWorkshop = carAtWorkshop,
            Submit = submit,
        };

        var response = await client.PostAsJsonAsync("/api/cases", request);
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Queue_AsHandler_ShowsSubmittedCasesWithCarAtWorkshopFirst()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        await CreateCaseAsync(erik, carAtWorkshop: false);
        await CreateCaseAsync(erik, carAtWorkshop: true);
        await CreateCaseAsync(erik, carAtWorkshop: true, submit: false);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);

        var queue = await sara.GetFromJsonAsync<List<CaseDto>>("/api/queue");

        Assert.NotEmpty(queue!);
        Assert.True(queue![0].CarAtWorkshop);
        Assert.All(queue, c => Assert.Equal(CaseStatus.Submitted, c.Status));
    }

    [Fact]
    public async Task Queue_AsTeamLeader_Returns200()
    {
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);

        var response = await johan.GetAsync("/api/queue");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Queue_AsWorkshopAdvisor_Returns403()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await erik.GetAsync("/api/queue");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Queue_WithoutToken_Returns401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/queue");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}