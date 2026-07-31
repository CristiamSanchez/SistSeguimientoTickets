using System.ComponentModel.DataAnnotations;

namespace SistemaSeguimientoTickets.ViewModels
{
    public class UsuarioCreateViewModel
    {
        [Required]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = string.Empty;
    }
}