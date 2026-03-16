using ContractHub.Application.Contracts.Dtos;

namespace ContractHub.Application.Contracts;

public interface IContractService
{
    Task<IReadOnlyList<ContractDto>> GetContractsAsync(CancellationToken cancellationToken = default);
    Task<ContractDetailsDto?> GetContractByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ContractDto>> GetExpiringContractsAsync(int days, CancellationToken cancellationToken = default);
    Task<Guid> CreateContractAsync(CreateContractRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateContractAsync(Guid id, UpdateContractRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteContractAsync(Guid id, CancellationToken cancellationToken = default);
}

