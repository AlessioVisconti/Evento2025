using System.ComponentModel.DataAnnotations;

namespace Back_U2_W3_D5_Evento.Model.Dto
{
    public class BigliettoCreateDto
    {
        

        [Required]
        public Guid EventoId { get; set; }


    }
}
