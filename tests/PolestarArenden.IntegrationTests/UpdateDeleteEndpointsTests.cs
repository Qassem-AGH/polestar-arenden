using System.Net;
using System.Net.Http.Json;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

// MB-3: PUT och DELETE på /api/cases/{id}.
public class UpdateDeleteEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CreateCaseRequest ValidRequest(bool submit = true, decimal estimatedCost = 14500m) => new()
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

    private static async Task<CaseDto> CreateCaseAsync(HttpClient client, bool submit)
    {
        var response = await client.PostAsJsonAsync("/api/cases", ValidRequest(submit));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CaseDto>())!;
    }

    [Fact]
    public async Task Update_DraftWithSubmit_Returns200AndSubmittedCase()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var draft = await CreateCaseAsync(erik, submit: false);

        var response = await erik.PutAsJsonAsync($"/api/cases/{draft.Id}",
            ValidRequest(submit: true, estimatedCost: 9800m));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<CaseDto>();
        Assert.Equal(CaseStatus.Submitted, updated!.Status);
        Assert.Equal(9800m, updated.EstimatedCost);
    }

    [Fact]
    public async Task Update_SubmittedCase_Returns403AndNothingChanges()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var submitted = await CreateCaseAsync(erik, submit: true);

        var response = await erik.PutAsJsonAsync($"/api/cases/{submitted.Id}",
            ValidRequest(estimatedCost: 19000m));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var details = await erik.GetFromJsonAsync<CaseDetailsDto>($"/api/cases/{submitted.Id}");
        Assert.Equal(14500m, details!.Case.EstimatedCost);
    }

    [Fact]
    public async Task Delete_Draft_Returns204AndCaseIsGone()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var draft = await CreateCaseAsync(erik, submit: false);

        var response = await erik.DeleteAsync($"/api/cases/{draft.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var getResponse = await erik.GetAsync($"/api/cases/{draft.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_SubmittedCase_Returns403AndCaseRemains()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var submitted = await CreateCaseAsync(erik, submit: true);

        var response = await erik.DeleteAsync($"/api/cases/{submitted.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var getResponse = await erik.GetAsync($"/api/cases/{submitted.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_OtherWorkshopsCase_Returns404()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var draft = await CreateCaseAsync(erik, submit: false);
        var maria = await factory.CreateClientForAsync(TestUsers.Maria);

        var response = await maria.DeleteAsync($"/api/cases/{draft.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_OtherWorkshopsCase_Returns404()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var draft = await CreateCaseAsync(erik, submit: false);
        var maria = await factory.CreateClientForAsync(TestUsers.Maria);

        var response = await maria.PutAsJsonAsync($"/api/cases/{draft.Id}", ValidRequest());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AsHandler_Returns403()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var submitted = await CreateCaseAsync(erik, submit: true);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);

        var response = await sara.DeleteAsync($"/api/cases/{submitted.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}