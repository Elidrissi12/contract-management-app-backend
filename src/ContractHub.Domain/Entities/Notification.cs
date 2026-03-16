namespace ContractHub.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationPriority Priority { get; set; }
    public DateTime Date { get; set; }
    public bool IsRead { get; set; }
    public Guid? RelatedContractId { get; set; }

    public Contract? RelatedContract { get; set; }
}

public enum NotificationType
{
    Expiration = 1,
    Renewal = 2,
    Signature = 3,
    Success = 4,
    Info = 5
}

public enum NotificationPriority
{
    High = 1,
    Medium = 2,
    Low = 3
}

