using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class StatsServiceTests
{
    private static readonly DateTime Monday10 = new(2026, 12, 7, 10, 0, 0);

    private readonly AppDbContext _db;
    private readonly StatsService _service;
    private readonly User _erik;
    private readonly User _sara;

    public StatsServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        DbSeeder.Seed(_db);

        _service = new StatsService(_db);
        _erik = _db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
        _sara = _db.Users.Single(u => u.Email == "sara@arenden.test");
    }

    // Lägger in ett ärende direkt i databasen med bestämda tider, så att testet inte beror på klockan.
    private void AddCase(string status, DateTime submittedAt, DateTime? changedAt = null)
    {
        var theCase = new Case
        {
            WorkshopId = _erik.WorkshopId!.Value,
            CreatedById = _erik.Id,
            Vin = "ABCDE12345FGH6789",
            CarModel = "Polestar 2",
            FaultType = "Batteri",
            FaultDescription = "Test",
            EstimatedCost = 14500m,
            ProposedType = CaseTypes.Warranty,
            Status = status,
            CreatedAt = submittedAt,
            SubmittedAt = submittedAt,
        };

        theCase.Events.Add(new CaseEvent
        {
            UserId = _erik.Id,
            ToStatus = CaseStatus.Submitted,
            CreatedAt = submittedAt,
        });

        if (changedAt != null)
        {
            theCase.Events.Add(new CaseEvent
            {
                UserId = _sara.Id,
                FromStatus = CaseStatus.Submitted,
                ToStatus = status,
                CreatedAt = changedAt.Value,
            });
        }

        _db.Cases.Add(theCase);
        _db.SaveChanges();
    }

    [Fact]
    public async Task GetAsync_NoDecidedCases_ReturnsZeroAndNull()
    {
        AddCase(CaseStatus.Submitted, Monday10);

        var stats = await _service.GetAsync();

        Assert.Equal(0, stats.DecidedCount);
        Assert.Null(stats.AverageWorkingDays);
        Assert.Null(stats.PercentWithinTarget);
    }

    [Fact]
    public async Task GetAsync_TwoDecidedCases_CalculatesAverageAndPercent()
    {
        AddCase(CaseStatus.Decided, Monday10, Monday10.AddDays(1)); // 1 arbetsdag
        AddCase(CaseStatus.Decided, Monday10, Monday10.AddDays(3)); // 3 arbetsdagar

        var stats = await _service.GetAsync();

        Assert.Equal(2, stats.DecidedCount);
        Assert.Equal(2.0, stats.AverageWorkingDays);
        Assert.Equal(1, stats.WithinTargetCount);
        Assert.Equal(50, stats.PercentWithinTarget);
    }

    [Fact]
    public async Task GetAsync_CaseWaitingForTeamLeader_IsNotCounted()
    {
        AddCase(CaseStatus.AwaitingTeamLeader, Monday10, Monday10.AddDays(1));
        AddCase(CaseStatus.Decided, Monday10, Monday10.AddDays(1));

        var stats = await _service.GetAsync();

        Assert.Equal(1, stats.DecidedCount);
    }

    [Fact]
    public async Task GetAsync_DecisionOverWeekend_CountsOnlyWorkingDays()
    {
        var friday12 = new DateTime(2026, 12, 11, 12, 0, 0);
        AddCase(CaseStatus.Decided, friday12, friday12.AddDays(3)); // måndag 12:00

        var stats = await _service.GetAsync();

        Assert.Equal(1.0, stats.AverageWorkingDays);
        Assert.Equal(100, stats.PercentWithinTarget);
    }

    [Fact]
    public void DecisionTime_TimeAtWorkshop_IsNotCounted()
    {
        // Inskickat måndag 10:00 och beslutat onsdag 10:00: 2 arbetsdagar.
        // Hos verkstaden från måndag 12:00 till tisdag 12:00: 1 arbetsdag som inte räknas.
        var changes = new List<StatsService.StatusChange>
        {
            new(CaseStatus.Submitted, Monday10),
            new(CaseStatus.NeedsInfo, Monday10.AddHours(2)),
            new(CaseStatus.Submitted, Monday10.AddDays(1).AddHours(2)),
            new(CaseStatus.Decided, Monday10.AddDays(2)),
        };

        var days = StatsService.DecisionTime(Monday10, changes);

        Assert.Equal(1.0, days!.Value, precision: 6);
    }

    [Fact]
    public void DecisionTime_CaseNotDecided_ReturnsNull()
    {
        var changes = new List<StatsService.StatusChange> { new(CaseStatus.Submitted, Monday10) };

        var days = StatsService.DecisionTime(Monday10, changes);

        Assert.Null(days);
    }
}