using Microsoft.AspNetCore.Identity;

namespace Back_U2_W3_D5_Evento.Model.Entity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool Active { get; set; }
        public ICollection<Biglietto> Biglietti { get; set; }
        
    }
}
