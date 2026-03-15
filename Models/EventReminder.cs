using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class EventReminder : BaseEntity
    {
        [Required]
        public long EventId { get; set; }
        
        [Required]
        public DateTime ReminderTime { get; set; }
        
        [StringLength(20)]
        public string ReminderType { get; set; } = "BOTH";
        
        public bool IsSent { get; set; } = false;
        
        public DateTime? SentAt { get; set; }
        
        // Navigation properties
        [ForeignKey("EventId")]
        public virtual CalendarEvent Event { get; set; }
    }
}