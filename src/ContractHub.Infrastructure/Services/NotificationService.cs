using AutoMapper;
using AutoMapper.QueryableExtensions;
using ContractHub.Application.Notifications;
using ContractHub.Application.Notifications.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ContractHub.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly ContractHubDbContext _dbContext;
    private readonly IMapper _mapper;

    public NotificationService(ContractHubDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Notifications
            .AsNoTracking()
            .OrderByDescending(n => n.Date)
            .ProjectTo<NotificationDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> MarkAsReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Notifications.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        entity.IsRead = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteNotificationAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Notifications.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        _dbContext.Notifications.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

