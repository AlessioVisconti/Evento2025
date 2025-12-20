using System.ComponentModel.DataAnnotations;

namespace Back_U2_W3_D5_Evento.Model.Dto
{
    public class ArtistaCreateDto
    {
        [Required]
        public string Nome { get; set; }

        [Required]
        public string Genere { get; set; }

        [Required]
        public string Biografia { get; set; }
    }
}
