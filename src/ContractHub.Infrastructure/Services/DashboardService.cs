using AutoMapper;
using AutoMapper.QueryableExtensions;
using ContractHub.Application.Dashboard;
using ContractHub.Application.Dashboard.Dtos;
using ContractHub.Application.Contracts.Dtos;
using ContractHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractHub.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly ContractHubDbContext _dbContext;
    private readonly IMapper _mapper;

    public DashboardService(ContractHubDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalContracts = await _dbContext.Contracts.CountAsync(cancellationToken);
        var activeContracts = await _dbContext.Contracts.CountAsync(c => c.Status == ContractStatus.Active, cancellationToken);
        var expiredContracts = await _dbContext.Contracts.CountAsync(c => c.Status == ContractStatus.Expired, cancellationToken);
        var pendingContracts = await _dbContext.Contracts.CountAsync(c => c.Status == ContractStatus.Pending, cancellationToken);
        var totalClients = await _dbContext.Clients.CountAsync(cancellationToken);
        var unreadNotifications = await _dbContext.Notifications.CountAsync(n => !n.IsRead, cancellationToken);

        return new DashboardSummaryDto
        {
            TotalContracts = totalContracts,
            ActiveContracts = activeContracts,
            ExpiredContracts = expiredContracts,
            PendingContracts = pendingContracts,
            TotalClients = totalClients,
            UnreadNotifications = unreadNotifications
        };
    }

    public async Task<IReadOnlyList<ContractDto>> GetExpiringContractsAsync(int days, CancellationToken cancellationToken = default)
    {
        var threshold = DateTime.UtcNow.Date.AddDays(days);

        return await _dbContext.Contracts
            .AsNoTracking()
            .Where(c => c.Status == ContractStatus.Active && c.EndDate <= threshold)
            .OrderBy(c => c.EndDate)
            .ProjectTo<ContractDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

