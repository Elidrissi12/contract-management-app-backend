using AutoMapper;
using AutoMapper.QueryableExtensions;
using ContractHub.Application.Contracts;
using ContractHub.Application.Contracts.Dtos;
using ContractHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractHub.Infrastructure.Services;

public class ContractService : IContractService
{
    private readonly ContractHubDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<ContractService> _logger;

    public ContractService(ContractHubDbContext dbContext, IMapper mapper, ILogger<ContractService> logger)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ContractDto>> GetContractsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Contracts
            .AsNoTracking()
            .ProjectTo<ContractDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<ContractDetailsDto?> GetContractByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Contracts
            .Include(c => c.Client)
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectTo<ContractDetailsDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ContractDto>> GetExpiringContractsAsync(int days, CancellationToken cancellationToken = default)
    {
        var threshold = DateTime.UtcNow.Date.AddDays(days);

        return await _dbContext.Contracts
            .AsNoTracking()
            .Where(c => c.Status == ContractStatus.Active && c.EndDate <= threshold)
            .ProjectTo<ContractDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<Guid> CreateContractAsync(CreateContractRequest request, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Contract>(request);
        entity.Id = Guid.NewGuid();
        entity.Status = ContractStatus.Pending;
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;

        _dbContext.Contracts.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created contract {ContractId}", entity.Id);
        return entity.Id;
    }

    public async Task<bool> UpdateContractAsync(Guid id, UpdateContractRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Contracts.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated contract {ContractId}", entity.Id);
        return true;
    }

    public async Task<bool> DeleteContractAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Contracts.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        _dbContext.Contracts.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted contract {ContractId}", entity.Id);
        return true;
    }
}

