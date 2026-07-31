using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaSeguimientoTickets.Models
{
    [Table("ProductoModulo")]
    public class ProductoModulo
    {
        [Key]
        public int IdProductoModulo { get; set; }

        [Required]
        [StringLength(150)]
        public string NombreProductoModulo { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public ICollection<TicketASeguir>? Tickets { get; set; }
    }
}