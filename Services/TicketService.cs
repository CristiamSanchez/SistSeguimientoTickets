using Microsoft.EntityFrameworkCore;
using SistemaSeguimientoTickets.Data;
using SistemaSeguimientoTickets.Models;

namespace SistemaSeguimientoTickets.Services
{
    public class TicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<TicketASeguir> ObtenerTicketsFiltrados(
                                                            string? busqueda,
                                                            int? idEstado,
                                                            int? idPrioridad,
                                                            DateTime? fechaDesde,
                                                            DateTime? fechaHasta,
                                                            string? solicitante,
                                                            string? semaforoSLA)
        {
            var query = _context.TicketsASeguir
                .Include(t => t.EstadoTicket)
                .Include(t => t.PrioridadTicket)
                .Include(t => t.ProductoModulo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(t =>
                    t.NumeroTicket.Contains(busqueda) ||
                    t.Asunto.Contains(busqueda) ||
                    t.NomCreoTicket.Contains(busqueda) ||
                    (t.Solicitante != null && t.Solicitante.Contains(busqueda)));
            }

            if (idEstado.HasValue)
            {
                query = query.Where(t => t.IdEstado == idEstado.Value);
            }

            if (idPrioridad.HasValue)
            {
                query = query.Where(t => t.IdPrioridad == idPrioridad.Value);
            }

            if (fechaDesde.HasValue)
            {
                query = query.Where(t => t.FechaTicket >= fechaDesde.Value);
            }

            if (fechaHasta.HasValue)
            {
                var fechaHastaFinal = fechaHasta.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(t => t.FechaTicket <= fechaHastaFinal);
            }         
            if (!string.IsNullOrWhiteSpace(solicitante))
            {
                query = query.Where(t => t.Solicitante != null && t.Solicitante.Contains(solicitante));
            }

            var lista = query
                            .OrderByDescending(t => t.FechaTicket)
                            .ToList();

                        if (!string.IsNullOrWhiteSpace(semaforoSLA))
                        {
                            lista = lista
                                .Where(t => ObtenerSemaforoSLA(t) == semaforoSLA)
                                .ToList();
                        }
                        
            return lista;
        }

        public string ObtenerSemaforoSLA(TicketASeguir ticket)
        {
            var estado = ticket.EstadoTicket?.DescEstado?.Trim().ToLower();

            var esFinalizado =
                estado == "cerrado" ||
                estado == "resuelta" ||
                estado == "resuelto" ||
                estado == "anulada" ||
                estado == "anulado";

            if (ticket.FechaCierre != null || esFinalizado)
                return "Finalizado";

            if (ticket.PrioridadTicket?.TiempoMaximoSolucionHoras == null)
                return "Sin SLA";

            var ahora = DateTime.Now;
            var fechaLimite = ticket.FechaTicket.AddHours(ticket.PrioridadTicket.TiempoMaximoSolucionHoras.Value);
            var totalHoras = ticket.PrioridadTicket.TiempoMaximoSolucionHoras.Value;
            var horasConsumidas = (ahora - ticket.FechaTicket).TotalHours;
            var porcentajeConsumido = (horasConsumidas / totalHoras) * 100;

            if (ahora > fechaLimite)
                return "Rojo";

            if (porcentajeConsumido >= 80)
                return "Amarillo";

            return "Verde";
        }
    
    }
}