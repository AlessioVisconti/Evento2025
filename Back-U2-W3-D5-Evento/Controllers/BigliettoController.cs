using Back_U2_W3_D5_Evento.Model.Dto;
using Back_U2_W3_D5_Evento.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Back_U2_W3_D5_Evento.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BigliettiController : ControllerBase
    {
        private readonly BigliettoService _service;

        public BigliettiController(BigliettoService service)
        {
            _service = service;
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var biglietto = await _service.GetByIdAsync(id);
            if (biglietto == null)
                return NotFound();

            return Ok(biglietto);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("create-for-event")]
        public async Task<IActionResult> CreateForEvento([FromBody] BigliettoBulkCreateDto dto)
        {
            var result = await _service.CreateTicketsForEventoAsync(dto.EventoId, dto.Quantity);
            return Ok(result);
        }


        [Authorize(Roles = "User,SuperAdmin")]
        [HttpPost("reserve/{eventoId}")]
        public async Task<IActionResult> Reserve(Guid eventoId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var ticket = await _service.ReserveTicketAsync(eventoId, userId);
            if (ticket == null)
                return BadRequest("Nessun biglietto disponibile per questo evento.");

            return Ok(ticket);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!await _service.DeleteAsync(id))
                return NotFound();

            return NoContent();
        }
    }
}