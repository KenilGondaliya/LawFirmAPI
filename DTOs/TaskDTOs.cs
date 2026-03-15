using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    // Task List DTO
    public class TaskListDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public string Priority { get; set; }
        public string PriorityColor { get; set; }
        public DateTime? DueDate { get; set; }
        public TimeSpan? DueTime { get; set; }
        public string MatterName { get; set; }
        public long? MatterId { get; set; }
        public string ContactName { get; set; }
        public List<string> Assignees { get; set; }
        public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.Today && !CompletedAt.HasValue;
        public DateTime? CompletedAt { get; set; }
        public string CompletedByName { get; set; }
    }

    // Task Detail DTO
    public class TaskDetailDto : TaskListDto
    {
        public string Description { get; set; }
        public long StatusId { get; set; }
        public long PriorityId { get; set; }
        public decimal? EstimatedHours { get; set; }
        public long? ParentTaskId { get; set; }
        public string ParentTaskTitle { get; set; }
        public long CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<TaskCommentDto> Comments { get; set; }
        public List<TaskAssigneeDto> AssigneeDetails { get; set; }
    }

    // Create Task DTO
    public class CreateTaskDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public long StatusId { get; set; }

        [Required]
        public long PriorityId { get; set; }

        public long? MatterId { get; set; }
        public long? ContactId { get; set; }

        public DateTime? DueDate { get; set; }
        public TimeSpan? DueTime { get; set; }

        public decimal? EstimatedHours { get; set; }

        public long? ParentTaskId { get; set; }

        public List<long> AssigneeIds { get; set; }
    }

    // Update Task DTO
    public class UpdateTaskDto : CreateTaskDto
    {
        public long Id { get; set; }
    }

    // Task Comment DTO
    public class TaskCommentDto
    {
        public long Id { get; set; }
        public string Comment { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string UserProfileImage { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTaskCommentDto
    {
        [Required]
        public long TaskId { get; set; }

        [Required]
        public string Comment { get; set; }
    }

    // Task Assignee DTO
    public class TaskAssigneeDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string ProfileImage { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime AssignedAt { get; set; }
    }

    // Update Task Status DTO
    public class UpdateTaskStatusDto
    {
        [Required]
        public long StatusId { get; set; }
    }
}