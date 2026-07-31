namespace SistemaSeguimientoTickets.ViewModels
{
    public class DetalleSLAViewModel
    {
        public string NumeroTicket { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
        public DateTime FechaTicket { get; set; }
        public int? HorasSLA { get; set; }
        public DateTime? FechaLimite { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string EstadoSLA { get; set; } = string.Empty;
        public double? HorasDiferencia { get; set; }
    }
}