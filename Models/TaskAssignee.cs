using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class TaskAssignee
    {
        public long TaskId { get; set; }
        public long UserId { get; set; }
        public long AssignedBy { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public bool IsPrimary { get; set; } = false;
        
        // Navigation properties
        [ForeignKey("TaskId")]
        public virtual Task Task { get; set; } = null!;
        
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
        
        [ForeignKey("AssignedBy")]
        public virtual User AssignedByUser { get; set; } = null!;
    }
}