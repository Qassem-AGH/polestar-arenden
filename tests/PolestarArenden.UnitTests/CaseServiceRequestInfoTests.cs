using Microsoft.EntityFrameworkCore;
using PolestarArenden.Api.Data;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Errors;
using PolestarArenden.Api.Models;
using PolestarArenden.Api.Services;

namespace PolestarArenden.UnitTests;

// US-2.3 och US-1.4: handläggaren begär mer information och verkstaden kompletterar.
public class CaseServiceRequestInfoTests
{
    private readonly AppDbContext _db;
    private readonly CaseService _service;
    private readonly User _erik;
    private readonly User _sara;

    public CaseServiceRequestInfoTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        DbSeeder.Seed(_db);

        _service = new CaseService(_db);
        _erik = _db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
        _sara = _db.Users.Single(u => u.Email == "sara@arenden.test");
    }

    private static CreateCaseRequest Request(bool submit) => new()
    {
        Vin = "ABCDE12345FGH6789",
        CarModel = "Polestar 2",
        Mileage = 52000,
        FaultType = "Batteri",
        FaultDescription = "Räckvidden har sjunkit kraftigt.",
        EstimatedCost = 14500m,
        ProposedType = CaseTypes.Warranty,
        Submit = submit,
    };

    private static RequestInfoRequest Message() => new() { Message = "Skicka en bild på felkoden." };

    private async Task<int> CreateAsync(bool submit)
    {
        var created = await _service.CreateAsync(Request(submit), _erik.Id, _erik.WorkshopId!.Value);
        return created.Id;
    }

    [Fact]
    public async Task RequestInfoAsync_SubmittedCase_SetsNeedsInfoAndSavesMessage()
    {
        var id = await CreateAsync(submit: true);

        var result = await _service.RequestInfoAsync(id, Message(), _sara.Id);

        Assert.Equal(CaseStatus.NeedsInfo, result.Status);
        var lastEvent = _db.CaseEvents.Where(e => e.CaseId == id).OrderBy(e => e.Id).Last();
        Assert.Equal(CaseStatus.NeedsInfo, lastEvent.ToStatus);
        Assert.Equal("Skicka en bild på felkoden.", lastEvent.Note);
        Assert.Equal(_sara.Id, lastEvent.UserId);
    }

    [Fact]
    public async Task RequestInfoAsync_Draft_ThrowsNotFoundException()
    {
        var id = await CreateAsync(submit: false);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.RequestInfoAsync(id, Message(), _sara.Id));
    }

    [Fact]
    public async Task RequestInfoAsync_CaseAlreadyAtWorkshop_ThrowsConflictException()
    {
        var id = await CreateAsync(submit: true);
        await _service.RequestInfoAsync(id, Message(), _sara.Id);

        await Assert.ThrowsAsync<ConflictException>(() => _service.RequestInfoAsync(id, Message(), _sara.Id));
    }

    [Fact]
    public async Task UpdateAsync_AfterRequestInfo_PutsCaseBackInQueue()
    {
        var id = await CreateAsync(submit: true);
        await _service.RequestInfoAsync(id, Message(), _sara.Id);

        var result = await _service.UpdateAsync(id, Request(submit: true), _erik.Id, _erik.WorkshopId!.Value);

        Assert.Equal(CaseStatus.Submitted, result.Status);
        var queue = await _service.GetQueueAsync();
        Assert.Contains(queue, c => c.Id == id);
    }
}