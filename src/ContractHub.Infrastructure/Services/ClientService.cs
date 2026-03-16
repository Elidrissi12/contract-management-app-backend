using AutoMapper;
using AutoMapper.QueryableExtensions;
using ContractHub.Application.Clients;
using ContractHub.Application.Clients.Dtos;
using ContractHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractHub.Infrastructure.Services;

public class ClientService : IClientService
{
    private readonly ContractHubDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<ClientService> _logger;

    public ClientService(ContractHubDbContext dbContext, IMapper mapper, ILogger<ClientService> logger)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ClientDto>> GetClientsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Clients
            .AsNoTracking()
            .ProjectTo<ClientDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<ClientDetailsDto?> GetClientByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Clients
            .AsNoTracking()
            .Where(c => c.Id == id)
            .ProjectTo<ClientDetailsDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> CreateClientAsync(CreateClientRequest request, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Client>(request);
        entity.Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;

        _dbContext.Clients.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created client {ClientId}", entity.Id);
        return entity.Id;
    }

    public async Task<bool> UpdateClientAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated client {ClientId}", entity.Id);
        return true;
    }

    public async Task<bool> DeleteClientAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        _dbContext.Clients.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted client {ClientId}", entity.Id);
        return true;
    }
}

