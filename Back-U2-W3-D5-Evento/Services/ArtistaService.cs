using Back_U2_W3_D5_Evento.Model.Dto;
using Back_U2_W3_D5_Evento.Model;
using Back_U2_W3_D5_Evento.Model.Entity;
using Microsoft.EntityFrameworkCore;
using Back_U2_W3_D5_Evento.Data;

namespace Back_U2_W3_D5_Evento.Services
{
    public class ArtistaService
    {
        private readonly EventoDbContext _context;

        public ArtistaService(EventoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ArtistaReadDto>> GetAllAsync()
        {
            return await _context.Artisti
                .Select(a => new ArtistaReadDto
                {
                    ArtistaId = a.ArtistaId,
                    Nome = a.Nome,
                    Genere = a.Genere,
                    Biografia = a.Biografia
                })
                .ToListAsync();
        }

        public async Task<ArtistaReadDto?> GetByIdAsync(Guid id)
        {
            return await _context.Artisti
                .Where(a => a.ArtistaId == id)
                .Select(a => new ArtistaReadDto
                {
                    ArtistaId = a.ArtistaId,
                    Nome = a.Nome,
                    Genere = a.Genere,
                    Biografia = a.Biografia
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ArtistaReadDto> CreateAsync(ArtistaCreateDto dto)
        {
            var artista = new Artista
            {
                ArtistaId = Guid.NewGuid(),
                Nome = dto.Nome,
                Genere = dto.Genere,
                Biografia = dto.Biografia
            };

            _context.Artisti.Add(artista);
            await _context.SaveChangesAsync();

            return new ArtistaReadDto
            {
                ArtistaId = artista.ArtistaId,
                Nome = artista.Nome,
                Genere = artista.Genere,
                Biografia = artista.Biografia
            };
        }

        public async Task<bool> UpdateAsync(Guid id, ArtistaCreateDto dto)
        {
            var artista = await _context.Artisti.FindAsync(id);
            if (artista == null)
                return false;

            artista.Nome = dto.Nome;
            artista.Genere = dto.Genere;
            artista.Biografia = dto.Biografia;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var artista = await _context.Artisti.FindAsync(id);
            if (artista == null)
                return false;

            _context.Artisti.Remove(artista);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}