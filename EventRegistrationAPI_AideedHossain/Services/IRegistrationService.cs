using EventRegistrationAPI_AideedHossain.DTOs;

namespace EventRegistrationAPI_AideedHossain.Services
{
    public interface IRegistrationService
    {
        Task<List<RegistrationDto>?> GetByEventIdAsync(int id);

        Task<RegistrationDto> CreateAsync(int id, CreateRegistrationDto dto);

        Task<bool> DeleteAsync(int id);
    }
}