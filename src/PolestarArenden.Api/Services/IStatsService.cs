using PolestarArenden.Api.Dtos;

namespace PolestarArenden.Api.Services;

public interface IStatsService
{
    Task<StatsDto> GetAsync();
}