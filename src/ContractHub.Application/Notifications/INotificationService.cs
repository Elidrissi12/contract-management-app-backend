using ContractHub.Application.Notifications.Dtos;

namespace ContractHub.Application.Notifications;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(CancellationToken cancellationToken = default);
    Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeleteNotificationAsync(Guid id, CancellationToken cancellationToken = default);
}

