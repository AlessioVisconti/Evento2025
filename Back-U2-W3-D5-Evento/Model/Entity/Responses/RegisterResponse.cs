using Microsoft.AspNetCore.Identity;

namespace Back_U2_W3_D5_Evento.Model.Entity.Responses
{
    public class RegisterResponse
    {
        public bool Success { get; set; }
        public IEnumerable<IdentityError>? Errors { get; set; }
        public string? Message { get; set; }
    }
}
