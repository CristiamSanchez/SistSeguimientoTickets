using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaSeguimientoTickets.Models
{
    [Table("HistorialTicket")]
    public class HistorialTicket
    {
        [Key]
        public int IdHistorial { get; set; }

        public int IdTicket { get; set; }

        public int? IdEstadoAnterior { get; set; }

        public int IdEstadoNuevo { get; set; }

        public string? Comentario { get; set; }

        public DateTime FechaCambio { get; set; }

        public string? UsuarioCambio { get; set; }

        [ForeignKey(nameof(IdTicket))]
        public TicketASeguir? Ticket { get; set; }

        [ForeignKey(nameof(IdEstadoNuevo))]
        public EstadoTicket? EstadoNuevo { get; set; }
    }
}