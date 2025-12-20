using Back_U2_W3_D5_Evento.Model.Dto;
using Back_U2_W3_D5_Evento.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Back_U2_W3_D5_Evento.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtistiController : ControllerBase
    {
        private readonly ArtistaService _service;

        public ArtistiController(ArtistaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var artista = await _service.GetByIdAsync(id);
            if (artista == null)
                return NotFound();

            return Ok(artista);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ArtistaCreateDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.ArtistaId }, created);
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ArtistaCreateDto dto)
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