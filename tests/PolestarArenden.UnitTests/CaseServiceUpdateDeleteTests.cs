using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

// MB-3: ändra och ta bort ärenden.
public class CaseServiceUpdateDeleteTests
{
    private readonly AppDbContext _db;
    private readonly CaseService _service;
    private readonly User _erik;
    private readonly User _maria;
    private readonly User _sara;

    public CaseServiceUpdateDeleteTests()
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

    private static CreateCaseRequest Request(bool submit, decimal estimatedCost = 14500m) => new()
    {
        Vin = "ABCDE12345FGH6789",
        CarModel = "Polestar 2",
        Mileage = 52000,
        FaultType = "Laddning",
        FaultDescription = "Bilen laddar ibland inte hemma.",
        EstimatedCost = estimatedCost,
        ProposedType = CaseTypes.Warranty,
        Submit = submit,
    };

    private async Task<int> CreateAsync(bool submit)
    {
        var created = await _service.CreateAsync(Request(submit), _erik.Id, _erik.WorkshopId!.Value);
        return created.Id;
    }

    [Fact]
    public async Task UpdateAsync_Draft_ChangesFieldsAndKeepsDraft()
    {
        var id = await CreateAsync(submit: false);

        var result = await _service.UpdateAsync(id, Request(submit: false, estimatedCost: 9800m),
            _erik.Id, _erik.WorkshopId!.Value);

        Assert.Equal(CaseStatus.Draft, result.Status);
        Assert.Equal(9800m, result.EstimatedCost);
        Assert.Null(result.SubmittedAt);
    }

    [Fact]
    public async Task UpdateAsync_DraftWithSubmit_SetsStatusSubmitted()
    {
        var id = await CreateAsync(submit: false);

        var result = await _service.UpdateAsync(id, Request(submit: true), _erik.Id, _erik.WorkshopId!.Value);

        Assert.Equal(CaseStatus.Submitted, result.Status);
        Assert.NotNull(result.SubmittedAt);
    }

    [Fact]
    public async Task UpdateAsync_SubmittedCase_ThrowsForbiddenExceptionAndChangesNothing()
    {
        var id = await CreateAsync(submit: true);

        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.UpdateAsync(id, Request(submit: true, estimatedCost: 19000m),
                _erik.Id, _erik.WorkshopId!.Value));

        Assert.Equal(14500m, _db.Cases.Single(c => c.Id == id).EstimatedCost);
    }

    [Fact]
    public async Task UpdateAsync_NeedsInfoWithSubmit_KeepsFirstSubmittedAt()
    {
        var id = await CreateAsync(submit: true);

        // Handläggaren ber om mer information (US-2.3).
        await _service.RequestInfoAsync(id, new RequestInfoRequest { Message = "Skicka en bild på felkoden." }, _sara.Id);
        var firstSubmittedAt = _db.Cases.Single(c => c.Id == id).SubmittedAt;

        var result = await _service.UpdateAsync(id, Request(submit: true), _erik.Id, _erik.WorkshopId!.Value);

        Assert.Equal(CaseStatus.Submitted, result.Status);
        Assert.Equal(firstSubmittedAt, result.SubmittedAt);
    }

    [Fact]
    public async Task UpdateAsync_OtherWorkshopsCase_ThrowsNotFoundException()
    {
        var id = await CreateAsync(submit: false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(id, Request(submit: false), _maria.Id, _maria.WorkshopId!.Value));
    }

    [Fact]
    public async Task DeleteAsync_Draft_RemovesCase()
    {
        var id = await CreateAsync(submit: false);

        await _service.DeleteAsync(id, _erik.WorkshopId!.Value);

        Assert.False(_db.Cases.Any(c => c.Id == id));
    }

    [Fact]
    public async Task DeleteAsync_SubmittedCase_ThrowsForbiddenExceptionAndCaseRemains()
    {
        var id = await CreateAsync(submit: true);

        await Assert.ThrowsAsync<ForbiddenException>(() => _service.DeleteAsync(id, _erik.WorkshopId!.Value));

        Assert.True(_db.Cases.Any(c => c.Id == id));
    }
}