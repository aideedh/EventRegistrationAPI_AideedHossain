using Microsoft.EntityFrameworkCore;
using EventRegistrationAPI_AideedHossain.Data;
using EventRegistrationAPI_AideedHossain.DTOs;
using EventRegistrationAPI_AideedHossain.Models;

namespace EventRegistrationAPI_AideedHossain.Services
{
    // Handles registration database operations and business rules
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RegistrationDto>?> GetByEventIdAsync(int id)
        {
            bool eventExists = await _context.Events
                .AnyAsync(campusEvent => campusEvent.EventId == id);

            if (!eventExists)
            {
                return null;
            }

            return await _context.Registrations
                .Where(registration => registration.EventId == id)
                .Select(registration => new RegistrationDto
                {
                    RegistrationId = registration.RegistrationId,
                    EventTitle = registration.Event.Title,
                    StudentName = registration.StudentName,
                    Email = registration.Email,
                    RegisteredOn = registration.RegisteredOn
                })
                .ToListAsync();
        }

        public async Task<RegistrationDto> CreateAsync(int id, CreateRegistrationDto dto)
        {
            var campusEvent = await _context.Events.FindAsync(id);

            // Rule 1: The event must exist
            if (campusEvent == null)
            {
                throw new KeyNotFoundException("Event not found.");
            }

            // Rule 2: Registration is not allowed for past events
            if (campusEvent.EventDate <= DateTime.Now)
            {
                throw new ArgumentException("Registration is closed for past events.");
            }

            // Rule 3: Prevent duplicate email registrations
            bool emailExists = await _context.Registrations
                .AnyAsync(registration =>
                    registration.EventId == id &&
                    registration.Email.ToLower() == dto.Email.ToLower());

            if (emailExists)
            {
                throw new InvalidOperationException("This email is already registered for this event.");
            }

            // Rule 4: Check whether the event has available spots
            int registeredCount = await _context.Registrations
                .CountAsync(registration => registration.EventId == id);

            if (registeredCount >= campusEvent.Capacity)
            {
                throw new InvalidOperationException("This event is full.");
            }

            var newRegistration = new Registration
            {
                EventId = id,
                StudentName = dto.StudentName,
                Email = dto.Email,
                RegisteredOn = DateTime.Now
            };

            _context.Registrations.Add(newRegistration);
            await _context.SaveChangesAsync();

            return new RegistrationDto
            {
                RegistrationId = newRegistration.RegistrationId,
                EventTitle = campusEvent.Title,
                StudentName = newRegistration.StudentName,
                Email = newRegistration.Email,
                RegisteredOn = newRegistration.RegisteredOn
            };
        }

        // Cancels an existing registration and frees a spot
        public async Task<bool> DeleteAsync(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);

            if (registration == null)
            {
                return false;
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}