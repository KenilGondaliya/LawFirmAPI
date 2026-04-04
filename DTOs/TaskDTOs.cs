using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    public class TaskListDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string? MatterTitle { get; set; }
        public string? Assignees { get; set; }
        public bool IsOverdue { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TaskDetailDto : TaskListDto
    {
        public string? Description { get; set; }
        public long? MatterId { get; set; }
        public long? ContactId { get; set; }
        public string? ContactName { get; set; }
        public DateTime? CompletedAt { get; set; }
        public decimal? EstimatedHours { get; set; }
        public decimal? ActualHours { get; set; }
        public bool IsRecurring { get; set; }
        public long? ParentTaskId { get; set; }
        public List<TaskAssigneeDto> AssigneesList { get; set; } = new();
        public List<TaskCommentDto> Comments { get; set; } = new();
        public long CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
    }

    public class CreateTaskDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public long StatusId { get; set; }

        [Required]
        public long PriorityId { get; set; }

        public DateTime? DueDate { get; set; }
        public TimeSpan? DueTime { get; set; }
        public long? MatterId { get; set; }
        public long? ContactId { get; set; }
        public decimal? EstimatedHours { get; set; }
        public List<long>? AssigneeUserIds { get; set; }
    }

    public class UpdateTaskDto : CreateTaskDto
    {
        public long Id { get; set; }
    }

    public class TaskAssigneeDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    public class TaskCommentDto
    {
        public long Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class TaskStatsDto
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int PendingTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int TasksDueToday { get; set; }
        public int TasksDueThisWeek { get; set; }
    }
}