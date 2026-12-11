using System.ComponentModel.DataAnnotations;
using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.UnitTests;

// US-1.3: ett utkast får sakna fält, men ett inskickat ärende måste vara ifyllt.
public class CreateCaseRequestTests
{
    // Bara bilmodell, feltyp och typ är ifyllda. Det är de fält som alltid har ett värde i formuläret.
    private static CreateCaseRequest AlmostEmpty(bool submit) => new()
    {
        CarModel = "Polestar 2",
        FaultType = "Batteri",
        ProposedType = CaseTypes.Warranty,
        Submit = submit,
    };

    // Samma kontroll som ASP.NET Core gör: först attributen på fälten, sedan Validate.
    private static List<ValidationResult> Validate(CreateCaseRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void Validate_DraftWithEmptyFields_HasNoErrors()
    {
        var errors = Validate(AlmostEmpty(submit: false));

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_SubmitWithEmptyFields_HasErrorForEachMissingField()
    {
        var errors = Validate(AlmostEmpty(submit: true));

        var fields = errors.SelectMany(e => e.MemberNames).ToList();
        Assert.Equal(new[] { "Vin", "Mileage", "FaultDescription", "EstimatedCost" }, fields);
    }

    [Fact]
    public void Validate_DraftWithInvalidVin_HasVinError()
    {
        var request = AlmostEmpty(submit: false);
        request.Vin = "123";

        var errors = Validate(request);

        var error = Assert.Single(errors);
        Assert.Contains("Vin", error.MemberNames);
    }
}