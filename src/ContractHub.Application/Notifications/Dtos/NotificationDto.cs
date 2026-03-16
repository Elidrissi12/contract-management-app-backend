using ContractHub.Domain.Entities;

namespace ContractHub.Application.Notifications.Dtos;

public class NotificationDto
{
    public Guid Id { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationPriority Priority { get; set; }
    public DateTime Date { get; set; }
    public bool IsRead { get; set; }
    public Guid? RelatedContractId { get; set; }
}

