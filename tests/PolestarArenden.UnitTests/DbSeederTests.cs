using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Models;

namespace PolestarArenden.UnitTests;

public class DbSeederTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        DbSeeder.Seed(db);
        return db;
    }

    [Fact]
    public void SeedDemoCases_AddsCasesInEveryStepOfTheFlow()
    {
        var db = CreateDb();

        DbSeeder.SeedDemoCases(db);

        var statuses = db.Cases.Select(c => c.Status).Distinct().ToList();
        Assert.Contains(CaseStatus.Draft, statuses);
        Assert.Contains(CaseStatus.Submitted, statuses);
        Assert.Contains(CaseStatus.AwaitingTeamLeader, statuses);
        Assert.Contains(CaseStatus.Decided, statuses);
    }

    [Fact]
    public void SeedDemoCases_RunTwice_AddsTheCasesOnlyOnce()
    {
        var db = CreateDb();

        DbSeeder.SeedDemoCases(db);
        var countAfterFirst = db.Cases.Count();
        DbSeeder.SeedDemoCases(db);

        Assert.Equal(countAfterFirst, db.Cases.Count());
    }

    [Fact]
    public void SeedDemoCases_UsesOnlyFakeChassisNumbers()
    {
        var db = CreateDb();

        DbSeeder.SeedDemoCases(db);

        Assert.All(db.Cases, c => Assert.StartsWith("FAKE", c.Vin));
    }
}
