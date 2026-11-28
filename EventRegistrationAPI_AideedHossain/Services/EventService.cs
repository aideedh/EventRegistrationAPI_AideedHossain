using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_AideedHossain.Data;
using EventRegistrationAPI_AideedHossain.DTOs;

namespace EventRegistrationAPI_AideedHossain.Services
{
    // Handles event database operations and DTO mapping
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        // Retrieves all events sorted by event date
        public async Task<List<EventDto>> GetAllAsync()
        {
            return await _context.Events
                .OrderBy(campusEvent => campusEvent.EventDate)
                .Select(campusEvent => new EventDto
                {
                    EventId = campusEvent.EventId,
                    Title = campusEvent.Title,
                    Location = campusEvent.Location,
                    EventDate = campusEvent.EventDate,
                    Capacity = campusEvent.Capacity,
                    RegisteredCount = campusEvent.Registrations.Count(),
                    SpotsLeft = campusEvent.Capacity - campusEvent.Registrations.Count()
                })
                .ToListAsync();
        }

        // Retrieves a specific event using its ID
        public async Task<EventDto?> GetByIdAsync(int id)
        {
            return await _context.Events
                .Where(campusEvent => campusEvent.EventId == id)
                .Select(campusEvent => new EventDto
                {
                    EventId = campusEvent.EventId,
                    Title = campusEvent.Title,
                    Location = campusEvent.Location,
                    EventDate = campusEvent.EventDate,
                    Capacity = campusEvent.Capacity,
                    RegisteredCount = campusEvent.Registrations.Count(),
                    SpotsLeft = campusEvent.Capacity - campusEvent.Registrations.Count()
                })
                .FirstOrDefaultAsync();
        }
    }
}