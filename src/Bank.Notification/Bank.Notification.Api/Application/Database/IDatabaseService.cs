using Bank.Notification.Api.Domain.Entities;

namespace Bank.Notification.Api.Application.Database
{
    public interface IDatabaseService
    {
        void EnsureDatabaseExists();
        Task<bool> AddAsync(NotificationEntity entity);
        Task<List<NotificationEntity>> GetAllAsync();
    }
}
