using System.ComponentModel.DataAnnotations;

namespace Back_U2_W3_D5_Evento.Model.Entity.Requests
{
    public class RegisterRequest
    {
        [Required]
        [StringLength(50, ErrorMessage = "Il nome non può superare i 50 caratteri")]
        public string FirsName { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "Il cognome non può superare i 50 caratteri")]
        public string LastName { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        [StringLength(50, ErrorMessage = "L'email non può superare i 50 caratteri")]
        public string Email { get; set; } = string.Empty;
        [Required]
        [Compare(nameof(Email))]
        [StringLength(50, ErrorMessage = "L'email di conferma deve coincidere cone l'email")]
        public string ConfirmEmail { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "La password deve essere")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password))]
        [StringLength(50, ErrorMessage = "Le password devono coincidere")]
        public string ConfirmPassword { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "L'Username non può superare i 50 caratteri")]
        public string UserName { get; set; } = string.Empty;
    }
}
