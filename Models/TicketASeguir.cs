using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaSeguimientoTickets.Models
{
    [Table("TicketsASeguir")]
    public class TicketASeguir
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string NumeroTicket { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Asunto { get; set; } = string.Empty;

        public string? DescTicket { get; set; }

        [Required]
        [StringLength(200)]
        public string NomCreoTicket { get; set; } = string.Empty;

        [Required]
        public int IdEstado { get; set; }

        public int? IdPrioridad { get; set; }

        [Required]
        public DateTime FechaTicket { get; set; }

        public DateTime? FechaPrimeraRespuesta { get; set; }

        public DateTime? FechaCierre { get; set; }

        public string? Observaciones { get; set; }

        public DateTime FechaCreacion { get; set; }

        public string? UsuarioCreacion { get; set; }

        public string? UsuarioModificacion { get; set; }

        public DateTime? FechaModificacion { get; set; }

        [ForeignKey(nameof(IdEstado))]
        public EstadoTicket? EstadoTicket { get; set; }

        [ForeignKey(nameof(IdPrioridad))]
        public PrioridadTicket? PrioridadTicket { get; set; }

        [StringLength(150)]
        public string? Solicitante { get; set; }

        [StringLength(500)]
        public string? EnlaceReferencia { get; set; }

        public int? IdProductoModulo { get; set; }

        [ForeignKey(nameof(IdProductoModulo))]
        public ProductoModulo? ProductoModulo { get; set; }

        public DateTime? FechaResolucion { get; set; }
        
    }
}