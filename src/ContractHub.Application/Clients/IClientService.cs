using ContractHub.Application.Clients.Dtos;

namespace ContractHub.Application.Clients;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetClientsAsync(CancellationToken cancellationToken = default);
    Task<ClientDetailsDto?> GetClientByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> CreateClientAsync(CreateClientRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateClientAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteClientAsync(Guid id, CancellationToken cancellationToken = default);
}

