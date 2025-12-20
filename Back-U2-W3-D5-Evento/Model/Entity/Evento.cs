using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Back_U2_W3_D5_Evento.Model.Entity
{
    public class Evento
    {
        [Key]
        public Guid EventoId { get; set; }
        [Required]
        public string Titolo { get; set; }
        [Required]
        public DateTime Data { get; set; }
        [Required]
        public string Luogo { get; set; }

        
        public Guid ArtistaId { get; set; }
        [ForeignKey(nameof(ArtistaId))]
        [DeleteBehavior(DeleteBehavior.NoAction)]
        public Artista Artista { get; set; }
        public ICollection<Biglietto>? Biglietti { get; set; }
    }
}
