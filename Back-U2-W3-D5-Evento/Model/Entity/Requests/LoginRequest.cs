using System.ComponentModel.DataAnnotations;

namespace Back_U2_W3_D5_Evento.Model.Entity.Requests
{
    public sealed class LoginRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
