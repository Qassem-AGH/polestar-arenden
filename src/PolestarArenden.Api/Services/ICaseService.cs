using PolestarArenden.Api.Dtos;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Services;

public interface ICaseService
{
    Task<CaseDto> CreateAsync(CreateCaseRequest request, int userId, int workshopId);

    Task<IReadOnlyList<CaseDto>> GetListAsync(CurrentUser user);

    // Null om ärendet inte finns eller om användaren inte får se det.
    Task<CaseDetailsDto?> GetByIdAsync(int id, CurrentUser user);


    // Kön: inskickade ärenden, bilen står kvar först, sedan äldst först.
    Task<IReadOnlyList<CaseDto>> GetQueueAsync();
}