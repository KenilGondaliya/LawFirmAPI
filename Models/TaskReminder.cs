using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("TaskReminders")]
    public class TaskReminder
    {
        [Key]
        public long Id { get; set; }
        
        public long TaskId { get; set; }
        
        public long UserId { get; set; }
        
        public DateTime ReminderTime { get; set; }
        
        [Required]
        [StringLength(20)]
        public string ReminderType { get; set; } = "BOTH";
        
        public bool IsSent { get; set; } = false;
        
        public DateTime? SentAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("TaskId")]
        public virtual Task Task { get; set; } = null!;
        
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}