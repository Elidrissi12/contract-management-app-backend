using ContractHub.Domain.Entities;

namespace ContractHub.Application.Contracts.Dtos;

public class ContractDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Guid ClientId { get; set; }
    public ContractType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Amount { get; set; }
    public ContractStatus Status { get; set; }
}

public class ContractDetailsDto : ContractDto
{
    public string? Description { get; set; }
    public string? PdfUrl { get; set; }
    public string ClientName { get; set; } = string.Empty;
}

public class CreateContractRequest
{
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Guid ClientId { get; set; }
    public ContractType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? PdfUrl { get; set; }
}

public class UpdateContractRequest
{
    public string Title { get; set; } = string.Empty;
    public ContractType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Amount { get; set; }
    public ContractStatus Status { get; set; }
    public string? Description { get; set; }
    public string? PdfUrl { get; set; }
}

