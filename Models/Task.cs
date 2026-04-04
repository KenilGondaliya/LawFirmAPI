using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Task : BaseEntity
    {
         public long FirmId { get; set; }
        
        public long? MatterId { get; set; }
        
        public long? ContactId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public long StatusId { get; set; }
        
        public long PriorityId { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public TimeSpan? DueTime { get; set; }
        
        public DateTime? CompletedAt { get; set; }
        
        public long? CompletedBy { get; set; }
        
        [Column(TypeName = "decimal(8,2)")]
        public decimal? EstimatedHours { get; set; }
        
        [Column(TypeName = "decimal(8,2)")]
        public decimal? ActualHours { get; set; }
        
        public bool IsRecurring { get; set; } = false;
        
        public string? RecurrencePattern { get; set; }
        
        public long? ParentTaskId { get; set; }
        
        public long CreatedBy { get; set; }
        
        public long? UpdatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; } = null!;
        
        [ForeignKey("MatterId")]
        public virtual Matter? Matter { get; set; }
        
        [ForeignKey("ContactId")]
        public virtual Contact? Contact { get; set; }
        
        [ForeignKey("StatusId")]
        public virtual TaskStatus Status { get; set; } = null!;
        
        [ForeignKey("PriorityId")]
        public virtual TaskPriority Priority { get; set; } = null!;
        
        [ForeignKey("CompletedBy")]
        public virtual User? CompletedByUser { get; set; }
        
        [ForeignKey("ParentTaskId")]
        public virtual Task? ParentTask { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; } = null!;
        
        [ForeignKey("UpdatedBy")]
        public virtual User? UpdatedByUser { get; set; }
        
        public virtual ICollection<TaskAssignee> Assignees { get; set; } = new List<TaskAssignee>();
        
        public virtual ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
        
        public virtual ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
        
        public virtual ICollection<TaskReminder> Reminders { get; set; } = new List<TaskReminder>();
        
        public virtual ICollection<Task> SubTasks { get; set; } = new List<Task>();
    }
}