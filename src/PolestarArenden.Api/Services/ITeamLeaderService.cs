using PolestarArenden.Api.Dtos;

namespace PolestarArenden.Api.Services;

public interface ITeamLeaderService
{
    Task<IReadOnlyList<PendingApprovalDto>> GetPendingAsync();

    Task<TeamLeaderApprovalResponse> ReviewAsync(int caseId, TeamLeaderApprovalRequest request, int teamLeaderId);
}