using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    [Table("EventRecurrence")]
    public class EventRecurrence
    {
        [Key]
        public long Id { get; set; }
        
        public long EventId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string RecurrencePattern { get; set; } = string.Empty;
        
        public int IntervalValue { get; set; } = 1;
        
        [StringLength(20)]
        public string? DaysOfWeek { get; set; }
        
        public int? DayOfMonth { get; set; }
        
        public int? MonthOfYear { get; set; }
        
        public DateTime StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        public int? Occurrences { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        [ForeignKey("EventId")]
        public virtual CalendarEvent Event { get; set; } = null!;
    }
}