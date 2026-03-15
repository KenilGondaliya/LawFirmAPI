using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class EventRecurrence : BaseEntity
    {
        [Required]
        public long EventId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string RecurrencePattern { get; set; } // DAILY, WEEKLY, MONTHLY, YEARLY
        
        public int IntervalValue { get; set; } = 1;
        
        [StringLength(20)]
        public string DaysOfWeek { get; set; }
        
        public int? DayOfMonth { get; set; }
        
        public int? MonthOfYear { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        public int? Occurrences { get; set; }
        
        // Navigation properties
        [ForeignKey("EventId")]
        public virtual CalendarEvent Event { get; set; }
    }
}