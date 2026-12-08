using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

public class CaseServiceTests
{
    private readonly AppDbContext _db;
    private readonly CaseService _service;
    private readonly User _erik;

    // xUnit skapar en ny instans för varje test, så varje test får en egen databas.
    public CaseServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        DbSeeder.Seed(_db);

        _service = new CaseService(_db);
        _erik = _db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
    }

    private static CreateCaseRequest ValidRequest(bool submit = true) => new()
    {
        Vin = "abcde12345fgh6789",
        CarModel = "Polestar 2",
        Mileage = 45000,
        FaultType = "Batteri",
        FaultDescription = "Räckvidden har sjunkit kraftigt.",
        EstimatedCost = 14500m,
        ProposedType = CaseTypes.Warranty,
        CarAtWorkshop = true,
        Submit = submit,
    };

    private Task<CaseDto> CreateAsErikAsync(CreateCaseRequest request) =>
        _service.CreateAsync(request, _erik.Id, _erik.WorkshopId!.Value);

    [Fact]
    public async Task CreateAsync_WhenSubmitted_HasStatusSubmittedAndSubmittedAt()
    {
        var result = await CreateAsErikAsync(ValidRequest(submit: true));

        Assert.Equal(CaseStatus.Submitted, result.Status);
        Assert.NotNull(result.SubmittedAt);
    }

    [Fact]
    public async Task CreateAsync_AsDraft_HasStatusDraftAndNoSubmittedAt()
    {
        var result = await CreateAsErikAsync(ValidRequest(submit: false));

        Assert.Equal(CaseStatus.Draft, result.Status);
        Assert.Null(result.SubmittedAt);
    }

    [Fact]
    public async Task CreateAsync_SavesVinInCapitalLetters()
    {
        var result = await CreateAsErikAsync(ValidRequest());

        Assert.Equal("ABCDE12345FGH6789", result.Vin);
    }

    [Fact]
    public async Task CreateAsync_SavesUsersWorkshopAndFirstHistoryEvent()
    {
        var result = await CreateAsErikAsync(ValidRequest());

        var saved = await _db.Cases.Include(c => c.Events).SingleAsync(c => c.Id == result.Id);
        Assert.Equal(_erik.WorkshopId!.Value, saved.WorkshopId);

        var firstEvent = Assert.Single(saved.Events);
        Assert.Null(firstEvent.FromStatus);
        Assert.Equal(CaseStatus.Submitted, firstEvent.ToStatus);
        Assert.Equal(_erik.Id, firstEvent.UserId);
    }
}