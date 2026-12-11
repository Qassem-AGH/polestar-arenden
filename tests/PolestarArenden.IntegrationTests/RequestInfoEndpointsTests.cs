using System.Net;
using System.Net.Http.Json;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

// US-2.3 och US-1.4: Sara begär mer information och Erik kompletterar.
public class RequestInfoEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CreateCaseRequest NewCase(string description = "Räckvidden har sjunkit kraftigt.") => new()
    {
        Vin = "ABCDE12345FGH6789",
        CarModel = "Polestar 2",
        Mileage = 45000,
        FaultType = "Batteri",
        FaultDescription = description,
        EstimatedCost = 14500m,
        ProposedType = CaseTypes.Warranty,
        Submit = true,
    };

    private static RequestInfoRequest Message(string text = "Skicka en bild på felkoden.") => new() { Message = text };

    private static string RequestInfoUrl(int caseId) => $"/api/cases/{caseId}/request-info";

    // Erik skickar in ett ärende och får tillbaka ärendenumret.
    private async Task<int> CreateSubmittedCaseAsync()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var response = await erik.PostAsJsonAsync("/api/cases", NewCase());
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<CaseDto>();
        return created!.Id;
    }

    [Fact]
    public async Task RequestInfo_AsHandler_WorkshopSeesWhatIsMissing()
    {
        var caseId = await CreateSubmittedCaseAsync();
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);

        var response = await sara.PostAsJsonAsync(RequestInfoUrl(caseId), Message());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var details = await erik.GetFromJsonAsync<CaseDetailsDto>($"/api/cases/{caseId}");
        Assert.Equal(CaseStatus.NeedsInfo, details!.Case.Status);
        Assert.Equal("Skicka en bild på felkoden.", details.History.Last().Note);
    }

    [Fact]
    public async Task RequestInfo_EmptyMessage_Returns400()
    {
        var caseId = await CreateSubmittedCaseAsync();
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);

        var response = await sara.PostAsJsonAsync(RequestInfoUrl(caseId), Message("   "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RequestInfo_DecidedCase_Returns409()
    {
        var caseId = await CreateSubmittedCaseAsync();
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var decision = await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision", new DecisionRequest
        {
            Outcome = DecisionOutcomes.Approved,
            Type = CaseTypes.Warranty,
            Motivation = "Motivering för testet.",
        });
        decision.EnsureSuccessStatusCode();

        var response = await sara.PostAsJsonAsync(RequestInfoUrl(caseId), Message());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task RequestInfo_AsWorkshopAdvisor_Returns403()
    {
        var caseId = await CreateSubmittedCaseAsync();
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await erik.PostAsJsonAsync(RequestInfoUrl(caseId), Message());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Complete_AfterRequestInfo_CaseIsBackInQueue()
    {
        var caseId = await CreateSubmittedCaseAsync();
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        (await sara.PostAsJsonAsync(RequestInfoUrl(caseId), Message())).EnsureSuccessStatusCode();
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await erik.PutAsJsonAsync($"/api/cases/{caseId}",
            NewCase("Räckvidden har sjunkit kraftigt. Felkod P0A80 från batteritestet."));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var queue = await sara.GetFromJsonAsync<List<CaseDto>>("/api/queue");
        Assert.Contains(queue!, c => c.Id == caseId);
    }
}