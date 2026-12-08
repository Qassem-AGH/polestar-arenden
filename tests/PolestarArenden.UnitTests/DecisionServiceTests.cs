using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class DecisionServiceTests
{
    private readonly AppDbContext _db;
    private readonly DecisionService _service;
    private readonly User _erik;
    private readonly User _sara;

    public DecisionServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        DbSeeder.Seed(_db);

        _service = new DecisionService(_db);
        _erik = _db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
        _sara = _db.Users.Single(u => u.Email == "sara@arenden.test");
    }

    private async Task<int> CreateCaseAsync(decimal estimatedCost = 14500m, bool submit = true)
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
            Submit = submit,
        };

        var created = await new CaseService(_db).CreateAsync(request, _erik.Id, _erik.WorkshopId!.Value);
        return created.Id;
    }

    private static DecisionRequest Request(string outcome, decimal? amount = null) => new()
    {
        Outcome = outcome,
        Type = CaseTypes.Warranty,
        ApprovedAmount = amount,
        Motivation = "Motivering för testet.",
    };

    [Fact]
    public async Task DecideAsync_Approved_SetsStatusDecidedAndFullAmount()
    {
        var caseId = await CreateCaseAsync(estimatedCost: 14500m);

        var result = await _service.DecideAsync(caseId, Request(DecisionOutcomes.Approved), _sara.Id);

        Assert.Equal(CaseStatus.Decided, result.Status);
        Assert.Equal(14500m, result.Decision.ApprovedAmount);
    }

    [Fact]
    public async Task DecideAsync_PartiallyApprovedWithoutAmount_ThrowsBusinessRuleException()
    {
        var caseId = await CreateCaseAsync();

        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.DecideAsync(caseId, Request(DecisionOutcomes.PartiallyApproved), _sara.Id));

        Assert.Equal("ApprovedAmount", error.Field);
    }

    [Fact]
    public async Task DecideAsync_PartiallyApprovedAboveEstimatedCost_ThrowsBusinessRuleException()
    {
        var caseId = await CreateCaseAsync(estimatedCost: 10000m);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.DecideAsync(caseId, Request(DecisionOutcomes.PartiallyApproved, 12000m), _sara.Id));
    }

    [Fact]
    public async Task DecideAsync_AmountOver20000_WaitsForTeamLeader()
    {
        var caseId = await CreateCaseAsync(estimatedCost: 25000m);

        var result = await _service.DecideAsync(caseId, Request(DecisionOutcomes.Approved), _sara.Id);

        Assert.Equal(CaseStatus.AwaitingTeamLeader, result.Status);
    }

    [Fact]
    public async Task DecideAsync_CaseAlreadyDecided_ThrowsConflictAndKeepsFirstDecision()
    {
        var caseId = await CreateCaseAsync();
        await _service.DecideAsync(caseId, Request(DecisionOutcomes.Rejected), _sara.Id);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.DecideAsync(caseId, Request(DecisionOutcomes.Approved), _sara.Id));

        var onlyDecision = Assert.Single(_db.Decisions.Where(d => d.CaseId == caseId));
        Assert.Equal(DecisionOutcomes.Rejected, onlyDecision.Outcome);
    }

    [Fact]
    public async Task DecideAsync_SavesWhoDecidedInHistory()
    {
        var caseId = await CreateCaseAsync();

        await _service.DecideAsync(caseId, Request(DecisionOutcomes.Approved), _sara.Id);

        var lastEvent = await _db.CaseEvents
            .Where(e => e.CaseId == caseId)
            .OrderByDescending(e => e.Id)
            .FirstAsync();
        Assert.Equal(CaseStatus.Submitted, lastEvent.FromStatus);
        Assert.Equal(CaseStatus.Decided, lastEvent.ToStatus);
        Assert.Equal(_sara.Id, lastEvent.UserId);
    }

    [Fact]
    public async Task DecideAsync_Draft_ThrowsNotFoundException()
    {
        var caseId = await CreateCaseAsync(submit: false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DecideAsync(caseId, Request(DecisionOutcomes.Approved), _sara.Id));
    }
}