using Back_U2_W3_D5_Evento.Data;
using Back_U2_W3_D5_Evento.Model.Dto;
using Back_U2_W3_D5_Evento.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace Back_U2_W3_D5_Evento.Services
{
    public class BigliettoService
    {
        private readonly EventoDbContext _context;

        public BigliettoService(EventoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BigliettoReadDto>> GetAllAsync()
        {
            return await _context.Biglietti
                .Include(b => b.Evento)
                .Include(b => b.User)
                .Select(b => new BigliettoReadDto
                {
                    BigliettoId = b.BigliettoId,
                    EventoId = b.EventoId,
                    EventoTitolo = b.Evento.Titolo,
                    UserId = b.UserId,
                    UserName = b.User != null ? b.User.UserName : null,
                    IsReserved = b.UserId != null
                })
                .ToListAsync();
        }
        public async Task<BigliettoReadDto?> GetByIdAsync(Guid id)
        {
            return await _context.Biglietti
                .Include(b => b.Evento)
                .Include(b => b.User)
                .Where(b => b.BigliettoId == id)
                .Select(b => new BigliettoReadDto
                {
                    BigliettoId = b.BigliettoId,
                    EventoId = b.EventoId,
                    EventoTitolo = b.Evento.Titolo,
                    UserId = b.UserId,
                    UserName = b.User != null ? b.User.UserName : null,
                    IsReserved = b.UserId != null
                })
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<BigliettoReadDto>> CreateTicketsForEventoAsync(Guid eventoId, int quantity)
        {
            var evento = await _context.Eventi.FindAsync(eventoId);
            if (evento == null)
                throw new Exception("Evento non trovato");

            var tickets = new List<Biglietto>();

            for (int i = 0; i < quantity; i++)
            {
                tickets.Add(new Biglietto
                {
                    BigliettoId = Guid.NewGuid(),
                    EventoId = eventoId,
                    UserId = null
                });
            }

            _context.Biglietti.AddRange(tickets);
            await _context.SaveChangesAsync();

            return tickets.Select(b => new BigliettoReadDto
            {
                BigliettoId = b.BigliettoId,
                EventoId = b.EventoId,
                EventoTitolo = evento.Titolo,
                UserId = null,
                UserName = null,
                IsReserved = false
            });
        }

        public async Task<BigliettoReadDto?> ReserveTicketAsync(Guid eventoId, string userId)
        {
            // controlla se l'utente ha già un biglietto per questo evento, essendo gratis va bene essere buoni ma non troppo
            var alreadyReserved = await _context.Biglietti
                .AnyAsync(b => b.EventoId == eventoId && b.UserId == userId);

            if (alreadyReserved)
                throw new Exception("Hai già un biglietto per questo evento");

            // prende il primo biglietto libero
            var ticket = await _context.Biglietti
                .Where(b => b.EventoId == eventoId && b.UserId == null)
                .FirstOrDefaultAsync();

            if (ticket == null)
                return null;

            ticket.UserId = userId;
            await _context.SaveChangesAsync();

            var evento = await _context.Eventi.FindAsync(eventoId);
            var user = await _context.Users.FindAsync(userId);

            return new BigliettoReadDto
            {
                BigliettoId = ticket.BigliettoId,
                EventoId = ticket.EventoId,
                EventoTitolo = evento?.Titolo ?? string.Empty,
                UserId = userId,
                UserName = user?.UserName ?? string.Empty,
                IsReserved = true
            };
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var biglietto = await _context.Biglietti.FindAsync(id);
            if (biglietto == null)
                return false;

            _context.Biglietti.Remove(biglietto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}