using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Back_U2_W3_D5_Evento.Model.Entity
{
    public class Artista
    {
        [Key]
        public Guid ArtistaId { get; set; }
        [Required]
        public string Nome { get; set; }
        [Required]
        public string Genere { get; set; }
        [Required]
        public string Biografia { get; set; }

       
        public ICollection<Evento>? Eventi{get;set;}

    }
}
