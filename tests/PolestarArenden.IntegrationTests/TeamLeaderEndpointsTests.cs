using System.Net;
using System.Net.Http.Json;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

public class TeamLeaderEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // Erik skickar in ett ärende på 32 000 kr och Sara godkänner det.
    // Ärendet får då status "Väntar på teamledare".
    private async Task<int> CreateCaseWaitingForTeamLeaderAsync()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var createResponse = await erik.PostAsJsonAsync("/api/cases", new CreateCaseRequest
        {
            Vin = "ABCDE12345FGH6789",
            CarModel = "Polestar 3",
            Mileage = 30000,
            FaultType = "Drivlina",
            FaultDescription = "Test",
            EstimatedCost = 32000m,
            ProposedType = CaseTypes.Warranty,
            Submit = true,
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<CaseDto>();

        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var decisionResponse = await sara.PostAsJsonAsync($"/api/cases/{created!.Id}/decision", new DecisionRequest
        {
            Outcome = DecisionOutcomes.Approved,
            Type = CaseTypes.Warranty,
            Motivation = "Motivering för testet.",
        });
        decisionResponse.EnsureSuccessStatusCode();

        return created.Id;
    }

    private static string ApprovalUrl(int caseId) => $"/api/cases/{caseId}/teamleader-approval";

    [Fact]
    public async Task Approve_AsTeamLeader_SetsStatusDecidedAndShowsNameInHistory()
    {
        var caseId = await CreateCaseWaitingForTeamLeaderAsync();
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);

        var response = await johan.PostAsJsonAsync(ApprovalUrl(caseId),
            new TeamLeaderApprovalRequest { Action = TeamLeaderActions.Approve });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var details = await johan.GetFromJsonAsync<CaseDetailsDto>($"/api/cases/{caseId}");
        Assert.Equal(CaseStatus.Decided, details!.Case.Status);
        Assert.Equal("Johan Karlsson", details.History.Last().UserName);
    }

    [Fact]
    public async Task SendBack_WithComment_SetsStatusSubmittedAndKeepsOldDecision()
    {
        var caseId = await CreateCaseWaitingForTeamLeaderAsync();
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);

        var response = await johan.PostAsJsonAsync(ApprovalUrl(caseId), new TeamLeaderApprovalRequest
        {
            Action = TeamLeaderActions.SendBack,
            Comment = "Kontrollera att felet inte beror på en olycka.",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var details = await johan.GetFromJsonAsync<CaseDetailsDto>($"/api/cases/{caseId}");
        Assert.Equal(CaseStatus.Submitted, details!.Case.Status);
        Assert.Single(details.Decisions);
        Assert.Equal("Kontrollera att felet inte beror på en olycka.", details.History.Last().Note);
    }

    [Fact]
    public async Task SendBack_WithoutComment_Returns400()
    {
        var caseId = await CreateCaseWaitingForTeamLeaderAsync();
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);

        var response = await johan.PostAsJsonAsync(ApprovalUrl(caseId),
            new TeamLeaderApprovalRequest { Action = TeamLeaderActions.SendBack });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Approve_Twice_Returns409()
    {
        var caseId = await CreateCaseWaitingForTeamLeaderAsync();
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);
        var approve = new TeamLeaderApprovalRequest { Action = TeamLeaderActions.Approve };
        await johan.PostAsJsonAsync(ApprovalUrl(caseId), approve);

        var response = await johan.PostAsJsonAsync(ApprovalUrl(caseId), approve);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Approve_AsHandler_Returns403()
    {
        var caseId = await CreateCaseWaitingForTeamLeaderAsync();
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);

        var response = await sara.PostAsJsonAsync(ApprovalUrl(caseId),
            new TeamLeaderApprovalRequest { Action = TeamLeaderActions.Approve });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Pending_AsTeamLeader_ShowsCaseWaitingForApproval()
    {
        var caseId = await CreateCaseWaitingForTeamLeaderAsync();
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);

        var pending = await johan.GetFromJsonAsync<List<PendingApprovalDto>>("/api/teamleader/pending");

        Assert.Contains(pending!, p => p.CaseId == caseId);
    }

    [Fact]
    public async Task Pending_AsWorkshopAdvisor_Returns403()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await erik.GetAsync("/api/teamleader/pending");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}