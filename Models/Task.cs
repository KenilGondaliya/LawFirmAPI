using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class Task : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        public long? MatterId { get; set; }
        
        public long? ContactId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; }
        
        public string Description { get; set; }

        public virtual ICollection<Task> SubTasks { get; set; }
        
        [Required]
        public long StatusId { get; set; }
        
        [Required]
        public long PriorityId { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public TimeSpan? DueTime { get; set; }
        
        public DateTime? CompletedAt { get; set; }
        
        public long? CompletedBy { get; set; }
        
        [Column(TypeName = "decimal(8,2)")]
        public decimal? EstimatedHours { get; set; }
        
        public long? ParentTaskId { get; set; }
        
        [Required]
        public long CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; }
        
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
        
        [ForeignKey("StatusId")]
        public virtual TaskStatus Status { get; set; }
        
        [ForeignKey("PriorityId")]
        public virtual TaskPriority Priority { get; set; }
        
        [ForeignKey("ParentTaskId")]
        public virtual Task ParentTask { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
        
        [ForeignKey("CompletedBy")]
        public virtual User CompletedByUser { get; set; }
        
        public virtual ICollection<TaskAssignee> Assignees { get; set; }
        public virtual ICollection<TaskComment> Comments { get; set; }
    }
}