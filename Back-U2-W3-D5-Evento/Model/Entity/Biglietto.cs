using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Back_U2_W3_D5_Evento.Model.Entity
{
    public class Biglietto
    {
        [Key]
        public Guid BigliettoId { get; set; }

        public Guid EventoId { get; set; }
        [ForeignKey(nameof(EventoId))]
        public Evento Evento { get; set; }

        public string? UserId { get; set; } 
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public bool IsReserved => UserId != null;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
