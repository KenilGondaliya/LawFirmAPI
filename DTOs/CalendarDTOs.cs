using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LawFirmAPI.DTOs
{
    // Calendar Event List DTO (for calendar views)
    public class CalendarEventDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public bool AllDay { get; set; }
        public string EventType { get; set; }
        public string Color { get; set; }
        public string Location { get; set; }
        public long? MatterId { get; set; }
        public string MatterName { get; set; }
        public long? ContactId { get; set; }
        public string ContactName { get; set; }
        public List<EventAttendeeDto> Attendees { get; set; }
    }

    // Event Detail DTO
    public class EventDetailDto : CalendarEventDto
    {
        public long FirmId { get; set; }
        public long CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public EventRecurrenceDto Recurrence { get; set; }
        public List<EventReminderDto> Reminders { get; set; }
    }

    // Create Event DTO
    public class CreateEventDto
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string Location { get; set; }

        [Required]
        public string EventType { get; set; } = "MEETING";

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        public bool IsAllDay { get; set; } = false;

        public string Color { get; set; }

        public long? MatterId { get; set; }
        public long? ContactId { get; set; }

        public List<long> AttendeeIds { get; set; }

        public EventRecurrenceInputDto Recurrence { get; set; }
        public List<EventReminderInputDto> Reminders { get; set; }
    }

    // Update Event DTO
    public class UpdateEventDto : CreateEventDto
    {
        public long Id { get; set; }
    }

    // Event Attendee DTO
    public class EventAttendeeDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string ProfileImage { get; set; }
        public string AttendeeType { get; set; }
        public string ResponseStatus { get; set; }
    }

    // Event Recurrence DTO
    public class EventRecurrenceDto
    {
        public string RecurrencePattern { get; set; }
        public int IntervalValue { get; set; }
        public string DaysOfWeek { get; set; }
        public int? DayOfMonth { get; set; }
        public int? MonthOfYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Occurrences { get; set; }
    }

    public class EventRecurrenceInputDto
    {
        [Required]
        public string RecurrencePattern { get; set; }

        public int IntervalValue { get; set; } = 1;

        public string DaysOfWeek { get; set; }
        public int? DayOfMonth { get; set; }
        public int? MonthOfYear { get; set; }

        public DateTime? EndDate { get; set; }
        public int? Occurrences { get; set; }
    }

    // Event Reminder DTO
    public class EventReminderDto
    {
        public long Id { get; set; }
        public DateTime ReminderTime { get; set; }
        public string ReminderType { get; set; }
        public bool IsSent { get; set; }
    }

    public class EventReminderInputDto
    {
        [Required]
        public DateTime ReminderTime { get; set; }

        public string ReminderType { get; set; } = "BOTH";
    }
}