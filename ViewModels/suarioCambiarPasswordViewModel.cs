using System.ComponentModel.DataAnnotations;

namespace SistemaSeguimientoTickets.ViewModels
{
    public class UsuarioCambiarPasswordViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required]
        [Compare("NuevaPassword", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}