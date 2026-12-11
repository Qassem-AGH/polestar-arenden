using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.IntegrationTests;

public class CasesEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CreateCaseRequest ValidRequest(bool submit = true) => new()
    {
        Vin = "ABCDE12345FGH6789",
        CarModel = "Polestar 2",
        Mileage = 45000,
        FaultType = "Batteri",
        FaultDescription = "Räckvidden har sjunkit kraftigt.",
        EstimatedCost = 14500m,
        ProposedType = CaseTypes.Warranty,
        CarAtWorkshop = true,
        Submit = submit,
    };

    private static async Task<CaseDto> CreateCaseAsync(HttpClient client, bool submit = true)
    {
        var response = await client.PostAsJsonAsync("/api/cases", ValidRequest(submit));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CaseDto>())!;
    }

    // ---------- POST /api/cases (US-1.1) ----------

    [Fact]
    public async Task Create_AsWorkshopAdvisor_Returns201AndSubmittedCase()
    {
        var client = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await client.PostAsJsonAsync("/api/cases", ValidRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var created = await response.Content.ReadFromJsonAsync<CaseDto>();
        Assert.Equal(CaseStatus.Submitted, created!.Status);
        Assert.Equal("Verkstad Göteborg", created.WorkshopName);
    }

    [Fact]
    public async Task Create_AsDraft_Returns201WithDraftStatus()
    {
        var client = await factory.CreateClientForAsync(TestUsers.Erik);

        var response = await client.PostAsJsonAsync("/api/cases", ValidRequest(submit: false));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CaseDto>();
        Assert.Equal(CaseStatus.Draft, created!.Status);
    }

    [Fact]
    public async Task Create_WithInvalidVin_Returns400WithVinError()
    {
        var client = await factory.CreateClientForAsync(TestUsers.Erik);
        var request = ValidRequest();
        request.Vin = "123";

        var response = await client.PostAsJsonAsync("/api/cases", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Vin"));
    }

    [Fact]
    public async Task Create_WithoutMileage_Returns400WithMileageError()
    {
        var client = await factory.CreateClientForAsync(TestUsers.Erik);
        var request = ValidRequest();
        request.Mileage = null;

        var response = await client.PostAsJsonAsync("/api/cases", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Mileage"));
    }

    [Fact]
    public async Task Create_DraftWithEmptyFields_Returns201()
    {
        var client = await factory.CreateClientForAsync(TestUsers.Erik);
        var request = new CreateCaseRequest
        {
            CarModel = "Polestar 2",
            FaultType = "Batteri",
            ProposedType = CaseTypes.Warranty,
            Submit = false,
        };

        var response = await client.PostAsJsonAsync("/api/cases", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CaseDto>();
        Assert.Equal(CaseStatus.Draft, created!.Status);
        Assert.Null(created.Mileage);
    }

    [Fact]
    public async Task Create_AsHandler_Returns403()
    {
        var client = await factory.CreateClientForAsync(TestUsers.Sara);

        var response = await client.PostAsJsonAsync("/api/cases", ValidRequest());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutToken_Returns401()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/cases", ValidRequest());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- GET /api/cases (US-1.2, MB-1) ----------

    [Fact]
    public async Task GetAll_AsWorkshopAdvisor_ReturnsOnlyOwnWorkshopsCases()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var maria = await factory.CreateClientForAsync(TestUsers.Maria);
        await CreateCaseAsync(erik);
        await CreateCaseAsync(maria);

        var cases = await erik.GetFromJsonAsync<List<CaseDto>>("/api/cases");

        Assert.NotEmpty(cases!);
        Assert.All(cases!, c => Assert.Equal("Verkstad Göteborg", c.WorkshopName));
    }

    [Fact]
    public async Task GetById_OwnCase_Returns200WithHistory()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var created = await CreateCaseAsync(erik);

        var response = await erik.GetAsync($"/api/cases/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var details = await response.Content.ReadFromJsonAsync<CaseDetailsDto>();
        Assert.Equal(created.Id, details!.Case.Id);
        Assert.NotEmpty(details.History);
    }

    [Fact]
    public async Task GetById_OtherWorkshopsCase_Returns404()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var maria = await factory.CreateClientForAsync(TestUsers.Maria);
        var eriksCase = await CreateCaseAsync(erik);

        var response = await maria.GetAsync($"/api/cases/{eriksCase.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_DraftAsHandler_Returns404()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var sara = await factory.CreateClientForAsync(TestUsers.Sara);
        var draft = await CreateCaseAsync(erik, submit: false);

        var response = await sara.GetAsync($"/api/cases/{draft.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Submit_DraftWithEmptyFields_Returns400()
    {
        var erik = await factory.CreateClientForAsync(TestUsers.Erik);
        var request = new CreateCaseRequest
        {
            CarModel = "Polestar 2",
            FaultType = "Batteri",
            ProposedType = CaseTypes.Warranty,
            Submit = false,
        };
        var createResponse = await erik.PostAsJsonAsync("/api/cases", request);
        createResponse.EnsureSuccessStatusCode();
        var draft = await createResponse.Content.ReadFromJsonAsync<CaseDto>();
        request.Submit = true;

        var response = await erik.PutAsJsonAsync($"/api/cases/{draft!.Id}", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey("Vin"));
    }
}