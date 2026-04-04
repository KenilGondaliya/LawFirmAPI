using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LawFirmAPI.DTOs;

namespace LawFirmAPI.Services.Interfaces
{
    public interface ICalendarService
    {
        Task<IEnumerable<CalendarEventDto>> GetEventsAsync(long firmId, DateTime? startDate = null, DateTime? endDate = null);
        Task<CalendarEventDto> GetEventByIdAsync(long id, long firmId);
        Task<CalendarEventDto> CreateEventAsync(CreateCalendarEventDto createEventDto, long firmId, long userId);
        Task<CalendarEventDto> UpdateEventAsync(UpdateCalendarEventDto updateEventDto, long firmId, long userId);
        Task<bool> DeleteEventAsync(long id, long firmId);
        Task<IEnumerable<CalendarEventDto>> GetEventsByDateAsync(DateTime date, long firmId);
        Task<IEnumerable<CalendarEventDto>> GetUpcomingEventsAsync(long firmId, int days = 7);
        Task<bool> AddAttendeeToEventAsync(long eventId, long userId, long firmId);
        Task<bool> RemoveAttendeeFromEventAsync(long eventId, long userId, long firmId);
        Task<CalendarEventDto> UpdateAttendeeStatusAsync(long eventId, long userId, string status, long firmId);
    }
}