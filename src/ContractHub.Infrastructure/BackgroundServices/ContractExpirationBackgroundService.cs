using ContractHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ContractHub.Infrastructure.BackgroundServices;

public class ContractExpirationBackgroundService : BackgroundService
{
    private static readonly int[] NotificationDays = { 5, 10, 15 };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ContractExpirationBackgroundService> _logger;

    public ContractExpirationBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ContractExpirationBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Contract expiration background service started.");

        // Run once at startup, then every 24 hours.
        await ScanAndCreateNotificationsAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromDays(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await ScanAndCreateNotificationsAsync(stoppingToken);
        }
    }

    private async Task ScanAndCreateNotificationsAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ContractHubDbContext>();

            var today = DateTime.UtcNow.Date;

            foreach (var days in NotificationDays)
            {
                var targetDate = today.AddDays(days);

                var contracts = await dbContext.Contracts
                    .Where(c => c.Status == ContractStatus.Active && c.EndDate.Date == targetDate)
                    .ToListAsync(cancellationToken);

                foreach (var contract in contracts)
                {
                    var alreadyExists = await dbContext.Notifications.AnyAsync(
                        n => n.RelatedContractId == contract.Id &&
                             n.Type == NotificationType.Expiration &&
                             n.Date.Date == today,
                        cancellationToken);

                    if (alreadyExists)
                    {
                        continue;
                    }

                    var priority = days switch
                    {
                        <= 5 => NotificationPriority.High,
                        <= 10 => NotificationPriority.Medium,
                        _ => NotificationPriority.Low
                    };

                    var notification = new Domain.Entities.Notification
                    {
                        Id = Guid.NewGuid(),
                        Type = NotificationType.Expiration,
                        Title = $"Contract {contract.Number} expiring in {days} days",
                        Message = $"Contract \"{contract.Title}\" with number {contract.Number} will expire on {contract.EndDate:d}.",
                        Priority = priority,
                        Date = DateTime.UtcNow,
                        IsRead = false,
                        RelatedContractId = contract.Id
                    };

                    dbContext.Notifications.Add(notification);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while scanning contracts for expiration.");
        }
    }
}

