using System.ComponentModel.DataAnnotations;

namespace Back_U2_W3_D5_Evento.Model.Dto
{
    public class EventoCreateDto
    {
        [Required]
        public string Titolo { get; set; }

        [Required]
        public DateTime Data { get; set; }

        [Required]
        public string Luogo { get; set; }

        [Required]
        public Guid ArtistaId { get; set; }
    }
}
