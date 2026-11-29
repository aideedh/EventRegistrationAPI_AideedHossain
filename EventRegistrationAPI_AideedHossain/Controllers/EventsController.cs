using Microsoft.AspNetCore.Mvc;
using EventRegistrationAPI_AideedHossain.DTOs;
using EventRegistrationAPI_AideedHossain.Services;

namespace EventRegistrationAPI_AideedHossain.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet] // GET: api/Events
        public async Task<ActionResult<IEnumerable<EventDto>>> GetAllEvents()
        {
            var campusEvents = await _eventService.GetAllAsync();

            return Ok(campusEvents); // 200 OK
        }

        [HttpGet("{id}")] // GET: api/Events/5
        public async Task<ActionResult<EventDto>> GetEventById(int id)
        {
            var campusEvent = await _eventService.GetByIdAsync(id);

            if (campusEvent == null)
            {
                return NotFound(); // 404 Not Found
            }

            return Ok(campusEvent); // 200 OK
        }

        [HttpPost] // POST: api/Events
        public async Task<ActionResult<EventDto>> CreateEvent(CreateEventDto dto)
        {
            var createdEvent = await _eventService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetEventById),
                new { id = createdEvent.EventId }, createdEvent); // 201 Created
        }
    }
}