using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaSeguimientoTickets.Models
{
    [Table("PrioridadTicket")]
    public class PrioridadTicket
    {
        [Key]
        public int IdPrioridad { get; set; }

        [Required]
        [StringLength(50)]
        public string DescPrioridad { get; set; } = string.Empty;

        public int? HorasSLA { get; set; }

        public int? TiempoMaximoRespuestaHoras { get; set; }

        public int? TiempoMaximoSolucionHoras { get; set; }

        public string? Accion1 { get; set; }

        public string? Accion2 { get; set; }

        public string? Accion3 { get; set; }

        public bool Activo { get; set; }

        public ICollection<TicketASeguir>? Tickets { get; set; }
    }
}