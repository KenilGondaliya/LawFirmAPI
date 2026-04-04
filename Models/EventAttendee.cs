using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("EventAttendees")]
    public class EventAttendee
    {
        public long EventId { get; set; }
        
        public long UserId { get; set; }
        
        [StringLength(20)]
        public string AttendeeType { get; set; } = "REQUIRED";
        
        [StringLength(20)]
        public string ResponseStatus { get; set; } = "PENDING";
        
        public string? ResponseMessage { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("EventId")]
        public virtual CalendarEvent Event { get; set; } = null!;
        
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}