using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(long firmId);
        Task<DashboardStatsDto> GetDashboardStatsAsync(long firmId);
        Task<RecentActivitiesDto> GetRecentActivitiesAsync(long firmId, int limit = 10);
        Task<NotificationsDto> GetNotificationsAsync(long userId, bool unreadOnly = false);
        Task<bool> MarkNotificationAsReadAsync(long notificationId, long userId);
        Task<bool> MarkAllNotificationsAsReadAsync(long userId);
        Task<TasksSummaryDto> GetTasksSummaryAsync(long firmId, long userId);
        Task<BillsSummaryDto> GetBillsSummaryAsync(long firmId);
        Task<UpcomingEventsDto> GetUpcomingEventsAsync(long firmId, int days = 7);
    }
}