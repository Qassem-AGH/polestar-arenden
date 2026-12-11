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

    // Bara utkast och ärenden som behöver mer information får ändras (MB-3).
    Task<CaseDto> UpdateAsync(int id, CreateCaseRequest request, int userId, int workshopId);

    // Bara utkast får tas bort (MB-3).
    Task DeleteAsync(int id, int workshopId);

    // Handläggaren ber verkstaden om mer information. Bara inskickade ärenden (US-2.3).
    Task<RequestInfoResponse> RequestInfoAsync(int id, RequestInfoRequest request, int handlerId);
}