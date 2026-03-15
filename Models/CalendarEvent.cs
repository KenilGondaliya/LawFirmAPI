using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LawFirmAPI.Models
{
    public class CalendarEvent : BaseEntity
    {
        [Required]
        public long FirmId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        public string Location { get; set; }
        
        [StringLength(20)]
        public string EventType { get; set; } = "MEETING";
        
        [Required]
        public DateTime StartDateTime { get; set; }
        
        [Required]
        public DateTime EndDateTime { get; set; }
        
        public bool IsAllDay { get; set; } = false;
        
        [StringLength(7)]
        public string Color { get; set; }
        
        public long? MatterId { get; set; }
        
        public long? ContactId { get; set; }
        
        [Required]
        public long CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("FirmId")]
        public virtual Firm Firm { get; set; }
        
        [ForeignKey("MatterId")]
        public virtual Matter Matter { get; set; }
        
        [ForeignKey("ContactId")]
        public virtual Contact Contact { get; set; }
        
        [ForeignKey("CreatedBy")]
        public virtual User CreatedByUser { get; set; }
        
        public virtual ICollection<EventAttendee> Attendees { get; set; }
        public virtual ICollection<EventReminder> Reminders { get; set; }
        public virtual EventRecurrence Recurrence { get; set; }
    }
}