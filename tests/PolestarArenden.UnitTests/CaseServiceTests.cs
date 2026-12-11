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
    private readonly User _maria;
    private readonly User _sara;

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
        _maria = _db.Users.Single(u => u.Email == "maria@molndal.verkstad.test");
        _sara = _db.Users.Single(u => u.Email == "sara@arenden.test");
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

    private static CurrentUser As(User user) => new(user.Id, user.Role, user.WorkshopId);

    private Task<CaseDto> CreateAsAsync(User advisor, bool submit = true) =>
        _service.CreateAsync(ValidRequest(submit), advisor.Id, advisor.WorkshopId!.Value);

    // ---------- Skapa ärende (US-1.1) ----------

    [Fact]
    public async Task CreateAsync_WhenSubmitted_HasStatusSubmittedAndSubmittedAt()
    {
        var result = await CreateAsAsync(_erik, submit: true);

        Assert.Equal(CaseStatus.Submitted, result.Status);
        Assert.NotNull(result.SubmittedAt);
    }

    [Fact]
    public async Task CreateAsync_AsDraft_HasStatusDraftAndNoSubmittedAt()
    {
        var result = await CreateAsAsync(_erik, submit: false);

        Assert.Equal(CaseStatus.Draft, result.Status);
        Assert.Null(result.SubmittedAt);
    }

    [Fact]
    public async Task CreateAsync_SavesVinInCapitalLetters()
    {
        var result = await CreateAsAsync(_erik);

        Assert.Equal("ABCDE12345FGH6789", result.Vin);
    }

    [Fact]
    public async Task CreateAsync_SavesUsersWorkshopAndFirstHistoryEvent()
    {
        var result = await CreateAsAsync(_erik);

        var saved = await _db.Cases.Include(c => c.Events).SingleAsync(c => c.Id == result.Id);
        Assert.Equal(_erik.WorkshopId!.Value, saved.WorkshopId);

        var firstEvent = Assert.Single(saved.Events);
        Assert.Null(firstEvent.FromStatus);
        Assert.Equal(CaseStatus.Submitted, firstEvent.ToStatus);
        Assert.Equal(_erik.Id, firstEvent.UserId);
    }

    // ---------- Se ärenden (US-1.2, MB-1) ----------

    [Fact]
    public async Task GetListAsync_AsWorkshopAdvisor_ReturnsOnlyOwnWorkshopsCases()
    {
        var eriksCase = await CreateAsAsync(_erik);
        await CreateAsAsync(_maria);

        var result = await _service.GetListAsync(As(_erik));

        var only = Assert.Single(result);
        Assert.Equal(eriksCase.Id, only.Id);
    }

    [Fact]
    public async Task GetListAsync_AsHandler_ReturnsSubmittedCasesButNotDrafts()
    {
        var submitted = await CreateAsAsync(_erik, submit: true);
        await CreateAsAsync(_erik, submit: false);

        var result = await _service.GetListAsync(As(_sara));

        var only = Assert.Single(result);
        Assert.Equal(submitted.Id, only.Id);
    }

    [Fact]
    public async Task GetByIdAsync_OtherWorkshopsCase_ReturnsNull()
    {
        var eriksCase = await CreateAsAsync(_erik);

        var result = await _service.GetByIdAsync(eriksCase.Id, As(_maria));

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_OwnCase_ReturnsCaseWithHistory()
    {
        var eriksCase = await CreateAsAsync(_erik);

        var result = await _service.GetByIdAsync(eriksCase.Id, As(_erik));

        Assert.NotNull(result);
        Assert.Equal(eriksCase.Id, result.Case.Id);
        var firstEvent = Assert.Single(result.History);
        Assert.Equal("Erik Andersson", firstEvent.UserName);
    }

    // ---------- Spara utkast (US-1.3) ----------

    [Fact]
    public async Task CreateAsync_DraftWithEmptyFields_SavesDraftWithoutValues()
    {
        var request = new CreateCaseRequest
        {
            CarModel = "Polestar 2",
            FaultType = "Batteri",
            ProposedType = CaseTypes.Warranty,
            Submit = false,
        };

        var result = await _service.CreateAsync(request, _erik.Id, _erik.WorkshopId!.Value);

        Assert.Equal(CaseStatus.Draft, result.Status);
        Assert.Equal(string.Empty, result.Vin);
        Assert.Null(result.Mileage);
        Assert.Null(result.EstimatedCost);
    }
}