using Back_U2_W3_D5_Evento.Model.Dto;
using Back_U2_W3_D5_Evento.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Back_U2_W3_D5_Evento.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventiController : ControllerBase
    {
        private readonly EventoService _service;

        public EventiController(EventoService service)
        {
            _service = service;
        }
        [Authorize(Roles = "SuperAdmin,User")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var eventi = await _service.GetAllAsync();
            return Ok(eventi);
        }
        [Authorize(Roles = "SuperAdmin,User")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var evento = await _service.GetByIdAsync(id);
            if (evento == null) return NotFound();
            return Ok(evento);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EventoCreateDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.EventoId }, created);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EventoCreateDto dto)
        {
            if (!await _service.UpdateAsync(id, dto))
                return NotFound();

            return NoContent();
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
