using Microsoft.AspNetCore.Mvc;
using EventRegistrationAPI_AideedHossain.DTOs;
using EventRegistrationAPI_AideedHossain.Services;

namespace EventRegistrationAPI_AideedHossain.Controllers
{
    // Handles API requests for event registrations.
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpGet("/api/events/{id}/registrations")]
        public async Task<ActionResult<IEnumerable<RegistrationDto>>> GetRegistrations(int id)
        {
            var registrations = await _registrationService.GetByEventIdAsync(id);

            if (registrations == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(registrations); // 200 OK
        }

        [HttpPost("/api/events/{id}/registrations")]
        public async Task<ActionResult<RegistrationDto>> CreateRegistration(int id, CreateRegistrationDto dto)
        {
            try
            {
                var createdRegistration = await _registrationService.CreateAsync(id, dto);

                return StatusCode(201, createdRegistration); // 201 Created
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(exception.Message); // 404 Not Found
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message); // 400 Bad Request
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(exception.Message); // 409 Conflict
            }
        }

        [HttpDelete("{id}")] // DELETE: api/Registrations/5
        public async Task<IActionResult> DeleteRegistration(int id)
        {
            var result = await _registrationService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(); // 404 Not Found
            }

            return NoContent(); // 204 No Content
        }
    }
}