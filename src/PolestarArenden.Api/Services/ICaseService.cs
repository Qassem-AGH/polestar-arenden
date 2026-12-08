using PolestarArenden.Api.Dtos;

namespace PolestarArenden.Api.Services;

public interface ICaseService
{
    Task<CaseDto> CreateAsync(CreateCaseRequest request, int userId, int workshopId);
}