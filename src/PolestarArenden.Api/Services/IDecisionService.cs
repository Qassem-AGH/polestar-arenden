using PolestarArenden.Api.Dtos;

namespace PolestarArenden.Api.Services;

public interface IDecisionService
{
    Task<DecisionResponse> DecideAsync(int caseId, DecisionRequest request, int handlerId);
}