using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

public class DecisionEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task<int> CreateCaseAsync(HttpClient advisor, decimal estimatedCost = 14500m)
    {
        var request = new CreateCaseRequest
        {
            Vin = "ABCDE12345FGH6789",
            CarModel = "Polestar 2",
            Mileage = 45000,
            FaultType = "Batteri",
            FaultDescription = "Test",
            EstimatedCost = estimatedCost,
            ProposedType = CaseTypes.Warranty,
            Submit = true,
        };

        var response = await advisor.PostAsJsonAsync("/api/cases", request);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<CaseDto>();
        return created!.Id;
    }

    private static DecisionRequest Request(string outcome, decimal? amount = null) => new()
    {
        Outcome = outcome,
        Type = CaseTypes.Warranty,
        ApprovedAmount = amount,
        Motivation = "Motivering för testet.",
    };

    [Fact]
    public async Task Decide_AsHandler_Returns200AndStatusDecided()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var caseId = await CreateCaseAsync(erik);

        var response = await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision", Request(DecisionOutcomes.Approved));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<DecisionResponse>();
        Assert.Equal(CaseStatus.Decided, result!.Status);
    }

    [Fact]
    public async Task Decide_WithoutMotivation_Returns400()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var caseId = await CreateCaseAsync(erik);
        var request = Request(DecisionOutcomes.Approved);
        request.Motivation = "";

        var response = await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Motivation"));
    }

    [Fact]
    public async Task Decide_PartiallyApprovedAboveCost_Returns400WithAmountError()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var caseId = await CreateCaseAsync(erik, estimatedCost: 10000m);

        var response = await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision",
            Request(DecisionOutcomes.PartiallyApproved, 12000m));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("ApprovedAmount"));
    }

    [Fact]
    public async Task Decide_Twice_Returns409()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var caseId = await CreateCaseAsync(erik);
        await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision", Request(DecisionOutcomes.Rejected));

        var response = await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision", Request(DecisionOutcomes.Approved));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Decide_AsTeamLeader_Returns403()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var johan = await factory.CreateClientForAsync(TestUsers.Johan);
        var caseId = await CreateCaseAsync(erik);

        var response = await johan.PostAsJsonAsync($"/api/cases/{caseId}/decision", Request(DecisionOutcomes.Approved));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    //Decide_AsWorkshopAdvisor_Returns403

    [Fact]
    public async Task Decide_AsWorkshopAdvisor_Returns403()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var caseId = await CreateCaseAsync(erik);

        var response = await erik.PostAsJsonAsync($"/api/cases/{caseId}/decision", Request(DecisionOutcomes.Approved));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var details = await erik.GetFromJsonAsync<CaseDetailsDto>($"/api/cases/{caseId}");
        Assert.Equal(CaseStatus.Submitted, details!.Case.Status);
        Assert.Empty(details.Decisions);
    }

    [Fact]
    public async Task GetById_AfterDecision_WorkshopSeesDecisionAmountAndMotivation()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var caseId = await CreateCaseAsync(erik);
        await sara.PostAsJsonAsync($"/api/cases/{caseId}/decision",
            Request(DecisionOutcomes.PartiallyApproved, 8000m));

        var details = await erik.GetFromJsonAsync<CaseDetailsDto>($"/api/cases/{caseId}");

        var decision = Assert.Single(details!.Decisions);
        Assert.Equal(8000m, decision.ApprovedAmount);
        Assert.Equal("Motivering för testet.", decision.Motivation);
    }
}