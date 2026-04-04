using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    public class CalendarEventDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string EventType { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public bool IsAllDay { get; set; }
        public string? Color { get; set; }
        public long? MatterId { get; set; }
        public string? MatterTitle { get; set; }
        public long? ContactId { get; set; }
        public string? ContactName { get; set; }
        public List<EventAttendeeDto> Attendees { get; set; } = new();
        public string? CreatedByName { get; set; }
    }

    public class CreateCalendarEventDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Location { get; set; }

        [Required]
        public string EventType { get; set; } = "MEETING";

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        public bool IsAllDay { get; set; } = false;
        public string? Color { get; set; }
        public long? MatterId { get; set; }
        public long? ContactId { get; set; }
        public List<long>? AttendeeUserIds { get; set; }
    }

    public class UpdateCalendarEventDto : CreateCalendarEventDto
    {
        public long Id { get; set; }
    }

    public class EventAttendeeDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string AttendeeType { get; set; } = string.Empty;
        public string ResponseStatus { get; set; } = string.Empty;
    }
}