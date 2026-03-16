using ContractHub.Application.Dashboard.Dtos;

namespace ContractHub.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Contracts.Dtos.ContractDto>> GetExpiringContractsAsync(int days, CancellationToken cancellationToken = default);
}

