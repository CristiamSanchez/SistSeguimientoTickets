using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaSeguimientoTickets.Models
{
    [Table("EstadoTicket")]
    public class EstadoTicket
    {
        [Key]
        public int IdEstado { get; set; }

        [Required]
        [StringLength(50)]
        public string DescEstado { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public ICollection<TicketASeguir>? Tickets { get; set; }
    }
}