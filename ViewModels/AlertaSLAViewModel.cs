namespace SistemaSeguimientoTickets.ViewModels
{
    public class AlertaSLAViewModel
    {
        public int Id { get; set; }
        public string NumeroTicket { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
        public DateTime FechaTicket { get; set; }
        public DateTime FechaLimite { get; set; }
        public double HorasRestantes { get; set; }
        public string TipoAlerta { get; set; } = string.Empty;
    }
}