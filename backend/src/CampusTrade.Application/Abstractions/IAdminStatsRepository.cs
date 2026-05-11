using CampusTrade.Application.Admin;

namespace CampusTrade.Application.Abstractions;

public interface IAdminStatsRepository
{
    Task<AdminDashboardDto> GetAsync(CancellationToken ct = default);
}
