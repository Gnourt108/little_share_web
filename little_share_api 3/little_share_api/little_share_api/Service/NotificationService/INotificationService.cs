using little_share_api.Models;

namespace little_share_api.Services.NotificationServices
{
    public interface INotificationService
    {
        Task CreateNotification(int userId, string title, string message, string type);
        Task<List<Notification>> GetUserNotifications(int userId);
        Task<int> GetUnreadCount(int userId);
        Task MarkAsRead(int notificationId);
        Task MarkAllAsRead(int userId);
    }
}
