using Back_U2_W3_D5_Evento.Data;
using Back_U2_W3_D5_Evento.Model.Dto;
using Back_U2_W3_D5_Evento.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace Back_U2_W3_D5_Evento.Services
{
    public class EventoService
    {
        private readonly EventoDbContext _context;

        public EventoService(EventoDbContext context)
        {
            _context = context;
        }

        // GET All
        public async Task<IEnumerable<EventoReadDto>> GetAllAsync()
        {
            return await _context.Eventi
                .Include(e => e.Artista)
                .Select(e => new EventoReadDto
                {
                    EventoId = e.EventoId,
                    Titolo = e.Titolo,
                    Data = e.Data,
                    Luogo = e.Luogo,
                    ArtistaId = e.ArtistaId,
                    ArtistaNome = e.Artista.Nome
                })
                .ToListAsync();
        }

        // GET by Id
        public async Task<EventoReadDto?> GetByIdAsync(Guid id)
        {
            return await _context.Eventi
                .Include(e => e.Artista)
                .Where(e => e.EventoId == id)
                .Select(e => new EventoReadDto
                {
                    EventoId = e.EventoId,
                    Titolo = e.Titolo,
                    Data = e.Data,
                    Luogo = e.Luogo,
                    ArtistaId = e.ArtistaId,
                    ArtistaNome = e.Artista.Nome
                })
                .FirstOrDefaultAsync();
        }

        // CREATE
        public async Task<EventoReadDto> CreateAsync(EventoCreateDto dto)
        {
            var evento = new Evento
            {
                EventoId = Guid.NewGuid(),
                Titolo = dto.Titolo,
                Data = dto.Data,
                Luogo = dto.Luogo,
                ArtistaId = dto.ArtistaId
            };

            _context.Eventi.Add(evento);
            await _context.SaveChangesAsync();

            // restituisco il DTO
            var artista = await _context.Artisti.FindAsync(dto.ArtistaId);
            return new EventoReadDto
            {
                EventoId = evento.EventoId,
                Titolo = evento.Titolo,
                Data = evento.Data,
                Luogo = evento.Luogo,
                ArtistaId = dto.ArtistaId,
                ArtistaNome = artista?.Nome ?? string.Empty
            };
        }

        // UPDATE
        public async Task<bool> UpdateAsync(Guid id, EventoCreateDto dto)
        {
            var evento = await _context.Eventi.FindAsync(id);
            if (evento == null) return false;

            evento.Titolo = dto.Titolo;
            evento.Data = dto.Data;
            evento.Luogo = dto.Luogo;
            evento.ArtistaId = dto.ArtistaId;

            await _context.SaveChangesAsync();
            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(Guid id)
        {
            var evento = await _context.Eventi.FindAsync(id);
            if (evento == null) return false;

            _context.Eventi.Remove(evento);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

