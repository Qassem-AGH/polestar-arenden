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
}