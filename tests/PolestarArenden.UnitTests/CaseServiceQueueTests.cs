using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class CaseServiceQueueTests
{
    private readonly AppDbContext _db;
    private readonly CaseService _service;
    private readonly User _erik;

    public CaseServiceQueueTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        DbSeeder.Seed(_db);

        _service = new CaseService(_db);
        _erik = _db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
    }

    // Skapar ett ärende och sätter när det skickades in, så att testet styr ordningen.
    private async Task<int> CreateCaseAsync(bool carAtWorkshop, int submittedDaysAgo, bool submit = true)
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

        var created = await _service.CreateAsync(request, _erik.Id, _erik.WorkshopId!.Value);

        if (submit)
        {
            var saved = await _db.Cases.SingleAsync(c => c.Id == created.Id);
            saved.SubmittedAt = DateTime.UtcNow.AddDays(-submittedDaysAgo);
            await _db.SaveChangesAsync();
        }

        return created.Id;
    }

    [Fact]
    public async Task GetQueueAsync_ShowsCarAtWorkshopFirstThenOldestFirst()
    {
        var oldNotAtWorkshop = await CreateCaseAsync(carAtWorkshop: false, submittedDaysAgo: 3);
        var newAtWorkshop = await CreateCaseAsync(carAtWorkshop: true, submittedDaysAgo: 0);
        var newerNotAtWorkshop = await CreateCaseAsync(carAtWorkshop: false, submittedDaysAgo: 1);

        var queue = await _service.GetQueueAsync();

        var expected = new[] { newAtWorkshop, oldNotAtWorkshop, newerNotAtWorkshop };
        Assert.Equal(expected, queue.Select(c => c.Id).ToArray());
    }

    [Fact]
    public async Task GetQueueAsync_DoesNotShowDrafts()
    {
        var submitted = await CreateCaseAsync(carAtWorkshop: false, submittedDaysAgo: 1);
        await CreateCaseAsync(carAtWorkshop: true, submittedDaysAgo: 0, submit: false);

        var queue = await _service.GetQueueAsync();

        var only = Assert.Single(queue);
        Assert.Equal(submitted, only.Id);
    }
}