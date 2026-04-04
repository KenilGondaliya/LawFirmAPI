using System;
using System.Collections.Generic;

namespace LawFirmAPI.DTOs
{
    public class DashboardSummaryDto
    {
        public int TotalMatters { get; set; }
        public int ActiveMatters { get; set; }
        public int TotalContacts { get; set; }
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int UpcomingEvents { get; set; }
        public decimal OutstandingBills { get; set; }
        public decimal RevenueThisMonth { get; set; }
    }

    public class DashboardStatsDto
    {
        public MattersStatsDto MattersStats { get; set; } = new();
        public TasksStatsDto TasksStats { get; set; } = new();
        public BillingStatsDto BillingStats { get; set; } = new();
    }

    public class MattersStatsDto
    {
        public int Total { get; set; }
        public int Open { get; set; }
        public int Pending { get; set; }
        public int Closed { get; set; }
        public int Litigation { get; set; }
        public int NonLitigation { get; set; }
    }

    public class TasksStatsDto
    {
        public int Total { get; set; }
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int Pending { get; set; }
        public int Overdue { get; set; }
        public int DueToday { get; set; }
        public int DueThisWeek { get; set; }
    }

    public class BillingStatsDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal Outstanding { get; set; }
        public decimal Overdue { get; set; }
        public int TotalBills { get; set; }
        public int PaidBills { get; set; }
        public int UnpaidBills { get; set; }
    }

    public class RecentActivitiesDto
    {
        public List<RecentActivityDto> Activities { get; set; } = new();
    }

    public class RecentActivityDto
    {
        public long Id { get; set; }
        public string ActivityType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? UserAvatar { get; set; }
        public DateTime CreatedAt { get; set; }
        public string TimeAgo => GetTimeAgo(CreatedAt);

        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.UtcNow - dateTime;
            if (timeSpan.Days > 7) return $"{timeSpan.Days / 7} weeks ago";
            if (timeSpan.Days > 0) return $"{timeSpan.Days} days ago";
            if (timeSpan.Hours > 0) return $"{timeSpan.Hours} hours ago";
            if (timeSpan.Minutes > 0) return $"{timeSpan.Minutes} minutes ago";
            return "Just now";
        }
    }

    public class NotificationsDto
    {
        public List<NotificationDto> Notifications { get; set; } = new();
        public int UnreadCount { get; set; }
    }

    public class NotificationDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string? NotificationType { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? RelatedEntityType { get; set; }
        public long? RelatedEntityId { get; set; }
    }

    public class TasksSummaryDto
    {
        public int TotalTasks { get; set; }
        public int CompletedToday { get; set; }
        public int OverdueTasks { get; set; }
        public List<TaskListDto> RecentTasks { get; set; } = new();
    }

    public class BillsSummaryDto
    {
        public int BillsDueThisWeek { get; set; }
        public int OverdueBills { get; set; }
        public decimal TotalOutstanding { get; set; }
        public List<BillListDto> RecentBills { get; set; } = new();
    }

    public class UpcomingEventsDto
    {
        public List<CalendarEventDto> Events { get; set; } = new();
        public int TotalCount { get; set; }
    }
}