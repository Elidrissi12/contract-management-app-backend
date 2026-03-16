namespace ContractHub.Domain.Entities;

public class Contract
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
    public string? Description { get; set; }
    public string? PdfUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Client? Client { get; set; }
}

public enum ContractType
{
    Service = 1,
    Supply = 2,
    Other = 3
}

public enum ContractStatus
{
    Pending = 1,
    Active = 2,
    Expired = 3
}

