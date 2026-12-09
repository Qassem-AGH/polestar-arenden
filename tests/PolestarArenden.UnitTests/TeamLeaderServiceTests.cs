using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class TeamLeaderServiceTests
{
    private readonly AppDbContext _db;
    private readonly TeamLeaderService _service;
    private readonly User _erik;
    private readonly User _sara;
    private readonly User _johan;

    public TeamLeaderServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        DbSeeder.Seed(_db);

        _service = new TeamLeaderService(_db);
        _erik = _db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
        _sara = _db.Users.Single(u => u.Email == "sara@arenden.test");
        _johan = _db.Users.Single(u => u.Email == "johan@arenden.test");
    }

    // Erik skickar in ett ärende och Sara godkänner hela kostnaden.
    // Över 20 000 kr väntar ärendet sedan på teamledaren.
    private async Task<int> CreateDecidedCaseAsync(decimal estimatedCost)
    {
        var request = new CreateCaseRequest
        {
            Vin = "ABCDE12345FGH6789",
            CarModel = "Polestar 3",
            Mileage = 30000,
            FaultType = "Drivlina",
            FaultDescription = "Test",
            EstimatedCost = estimatedCost,
            ProposedType = CaseTypes.Warranty,
            Submit = true,
        };

        var created = await new CaseService(_db).CreateAsync(request, _erik.Id, _erik.WorkshopId!.Value);
        await new DecisionService(_db).DecideAsync(created.Id, HandlerDecision(DecisionOutcomes.Approved), _sara.Id);
        return created.Id;
    }

    private static DecisionRequest HandlerDecision(string outcome, decimal? amount = null) => new()
    {
        Outcome = outcome,
        Type = CaseTypes.Warranty,
        ApprovedAmount = amount,
        Motivation = "Motivering för testet.",
    };

    private static TeamLeaderApprovalRequest Review(string action, string? comment = null) => new()
    {
        Action = action,
        Comment = comment,
    };

    [Fact]
    public async Task ReviewAsync_Approve_SetsStatusDecidedAndSavesTeamLeader()
    {
        var caseId = await CreateDecidedCaseAsync(32000m);

        var result = await _service.ReviewAsync(caseId, Review(TeamLeaderActions.Approve), _johan.Id);

        Assert.Equal(CaseStatus.Decided, result.Status);
        var decision = _db.Decisions.Single(d => d.CaseId == caseId);
        Assert.Equal(_johan.Id, decision.TeamLeaderId);
        Assert.NotNull(decision.TeamLeaderApprovedAt);
    }

    [Fact]
    public async Task ReviewAsync_SendBack_SetsStatusSubmittedAndKeepsDecision()
    {
        var caseId = await CreateDecidedCaseAsync(32000m);

        var result = await _service.ReviewAsync(caseId,
            Review(TeamLeaderActions.SendBack, "Kontrollera att felet inte beror på en olycka."), _johan.Id);

        Assert.Equal(CaseStatus.Submitted, result.Status);
        Assert.Single(_db.Decisions.Where(d => d.CaseId == caseId));
    }

    [Fact]
    public async Task ReviewAsync_SendBackWithoutComment_ThrowsBusinessRuleException()
    {
        var caseId = await CreateDecidedCaseAsync(32000m);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.ReviewAsync(caseId, Review(TeamLeaderActions.SendBack, "   "), _johan.Id));

        Assert.Equal("Comment", error.Field);
    }

    [Fact]
    public async Task ReviewAsync_CaseNotWaitingForTeamLeader_ThrowsConflictException()
    {
        var caseId = await CreateDecidedCaseAsync(14500m); // under 20 000 kr blir det Beslutat direkt

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.ReviewAsync(caseId, Review(TeamLeaderActions.Approve), _johan.Id));
    }

    [Fact]
    public async Task ReviewAsync_UnknownCase_ThrowsNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.ReviewAsync(9999, Review(TeamLeaderActions.Approve), _johan.Id));
    }

    [Fact]
    public async Task GetPendingAsync_ReturnsOnlyCasesWaitingForTeamLeader()
    {
        await CreateDecidedCaseAsync(32000m);
        await CreateDecidedCaseAsync(14500m);

        var pending = await _service.GetPendingAsync();

        var item = Assert.Single(pending);
        Assert.Equal(32000m, item.ApprovedAmount);
    }

    [Fact]
    public async Task GetPendingAsync_AfterSendBackAndNewDecision_ShowsOnlyLatestDecision()
    {
        var caseId = await CreateDecidedCaseAsync(32000m);
        await _service.ReviewAsync(caseId, Review(TeamLeaderActions.SendBack, "Sänk beloppet."), _johan.Id);
        await new DecisionService(_db).DecideAsync(caseId,
            HandlerDecision(DecisionOutcomes.PartiallyApproved, 25000m), _sara.Id);

        var pending = await _service.GetPendingAsync();

        var item = Assert.Single(pending);
        Assert.Equal(25000m, item.ApprovedAmount);
    }
}