using EventRegistrationAPI_AideedHossain.DTOs;

namespace EventRegistrationAPI_AideedHossain.Services
{
    public interface IEventService
    {
        Task<List<EventDto>> GetAllAsync();

        Task<EventDto?> GetByIdAsync(int id);

        Task<EventDto> CreateAsync(CreateEventDto dto);
    }
}