using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_AideedHossain.Data;
using EventRegistrationAPI_AideedHossain.DTOs;
using EventRegistrationAPI_AideedHossain.Models;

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

        // Creates a new campus event.
        public async Task<EventDto> CreateAsync(CreateEventDto dto)
        {
            // Map the DTO to an entity.
            var campusEvent = new Event
            {
                Title = dto.Title,
                Location = dto.Location,
                EventDate = dto.EventDate,
                Capacity = dto.Capacity
            };

            _context.Events.Add(campusEvent);
            await _context.SaveChangesAsync();

            // Map the saved entity to an output DTO.
            return new EventDto
            {
                EventId = campusEvent.EventId,
                Title = campusEvent.Title,
                Location = campusEvent.Location,
                EventDate = campusEvent.EventDate,
                Capacity = campusEvent.Capacity,
                RegisteredCount = 0,
                SpotsLeft = campusEvent.Capacity
            };
        }
    }
}