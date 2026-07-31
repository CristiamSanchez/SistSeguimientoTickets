using Microsoft.AspNetCore.Mvc;
using SistemaSeguimientoTickets.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaSeguimientoTickets.ViewModels;

namespace SistemaSeguimientoTickets.Controllers
{
    [Authorize]   
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult DiagnosticoSLA()
        {
            var ahora = DateTime.Now;

            var tickets = _context.TicketsASeguir
                .Include(t => t.EstadoTicket)
                .Include(t => t.PrioridadTicket)
                .ToList()
                .Select(t =>
                {
                    var horasSla = t.PrioridadTicket?.TiempoMaximoSolucionHoras;
                    DateTime? fechaLimite = horasSla == null
                        ? null
                        : t.FechaTicket.AddHours(horasSla.Value);

                    string estadoSla;

                    if (fechaLimite == null)
                    {
                        estadoSla = "Sin SLA";
                    }
                    else if (t.FechaCierre != null && t.FechaCierre <= fechaLimite)
                    {
                        estadoSla = "Cerrado dentro SLA";
                    }
                    else if (t.FechaCierre != null && t.FechaCierre > fechaLimite)
                    {
                        estadoSla = "Cerrado fuera SLA";
                    }
                    else if (ahora > fechaLimite)
                    {
                        estadoSla = "Vencido";
                    }
                    else
                    {
                        estadoSla = "Dentro SLA";
                    }

                    return new
                    {
                        t.NumeroTicket,
                        t.Asunto,
                        Estado = t.EstadoTicket?.DescEstado,
                        Prioridad = t.PrioridadTicket?.DescPrioridad,
                        FechaTicket = t.FechaTicket,
                        HorasSLA = horasSla,
                        FechaLimite = fechaLimite,
                        FechaCierre = t.FechaCierre,
                        EstadoSLA = estadoSla,
                        HorasDiferencia = fechaLimite == null
                            ? (double?)null
                            : Math.Round((fechaLimite.Value - ahora).TotalHours, 2)
                    };
                })
                .ToList();

            return Json(tickets);
        }


        public IActionResult DetalleSLA()
        {
            var ahora = DateTime.Now;

            var tickets = _context.TicketsASeguir
                .Include(t => t.EstadoTicket)
                .Include(t => t.PrioridadTicket)
                .ToList()
                .Select(t =>
                {
                    var horasSla = t.PrioridadTicket?.TiempoMaximoSolucionHoras;

                    DateTime? fechaLimite = horasSla == null
                        ? null
                        : t.FechaTicket.AddHours(horasSla.Value);

                    string estadoSla;

                    if (fechaLimite == null)
                    {
                        estadoSla = "Sin SLA";
                    }
                    else if (t.FechaCierre != null && t.FechaCierre <= fechaLimite)
                    {
                        estadoSla = "Cerrado dentro SLA";
                    }
                    else if (t.FechaCierre != null && t.FechaCierre > fechaLimite)
                    {
                        estadoSla = "Cerrado fuera SLA";
                    }
                    else if (ahora > fechaLimite)
                    {
                        estadoSla = "Vencido";
                    }
                    else
                    {
                        estadoSla = "Dentro SLA";
                    }

                    return new DetalleSLAViewModel
                    {
                        NumeroTicket = t.NumeroTicket,
                        Asunto = t.Asunto,
                        Estado = t.EstadoTicket?.DescEstado ?? "",
                        Prioridad = t.PrioridadTicket?.DescPrioridad ?? "",
                        FechaTicket = t.FechaTicket,
                        HorasSLA = horasSla,
                        FechaLimite = fechaLimite,
                        FechaCierre = t.FechaCierre,
                        EstadoSLA = estadoSla,
                        HorasDiferencia = fechaLimite == null
                            ? (double?)null
                            : Math.Round((fechaLimite.Value - ahora).TotalHours, 2)
                    };
                })
                .OrderBy(x => x.FechaLimite)
                .ToList();

            return View(tickets);
        }

public IActionResult AlertasSLA()
{
    var ahora = DateTime.Now;

    var tickets = _context.TicketsASeguir
        .Include(t => t.EstadoTicket)
        .Include(t => t.PrioridadTicket)
        .ToList()
        .Where(t => t.FechaCierre == null && t.PrioridadTicket?.TiempoMaximoSolucionHoras != null)
        .Select(t =>
        {
            var fechaLimite = t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value);
            var horasRestantes = Math.Round((fechaLimite - ahora).TotalHours, 2);

            var tipoAlerta = horasRestantes < 0
                ? "Vencido"
                : horasRestantes <= 4
                    ? "Próximo a vencer"
                    : "Dentro SLA";

            return new AlertaSLAViewModel
            {
                Id = t.Id,
                NumeroTicket = t.NumeroTicket,
                Asunto = t.Asunto,
                Estado = t.EstadoTicket?.DescEstado ?? "",
                Prioridad = t.PrioridadTicket?.DescPrioridad ?? "",
                FechaTicket = t.FechaTicket,
                FechaLimite = fechaLimite,
                HorasRestantes = horasRestantes,
                TipoAlerta = tipoAlerta
            };
        })
        .Where(t => t.TipoAlerta == "Vencido" || t.TipoAlerta == "Próximo a vencer")
        .OrderBy(t => t.FechaLimite)
        .ToList();

    return View(tickets);
}

/*         public IActionResult AlertasSLA()
        {
            var ahora = DateTime.Now;

            var tickets = _context.TicketsASeguir
                .Include(t => t.EstadoTicket)
                .Include(t => t.PrioridadTicket)
                .ToList()
                .Where(t => t.FechaCierre == null && t.PrioridadTicket?.TiempoMaximoSolucionHoras != null)
                .Select(t =>
                {
                    var fechaLimite = t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value);
                    var horasRestantes = Math.Round((fechaLimite - ahora).TotalHours, 2);

                    var tipoAlerta = horasRestantes < 0
                        ? "Vencido"
                        : horasRestantes <= 4
                            ? "Próximo a vencer"
                            : "Dentro SLA";

                    return new
                    {
                        t.Id,
                        t.NumeroTicket,
                        t.Asunto,
                        Estado = t.EstadoTicket?.DescEstado,
                        Prioridad = t.PrioridadTicket?.DescPrioridad,
                        t.FechaTicket,
                        FechaLimite = fechaLimite,
                        HorasRestantes = horasRestantes,
                        TipoAlerta = tipoAlerta
                    };
                })
                .Where(t => t.TipoAlerta == "Vencido" || t.TipoAlerta == "Próximo a vencer")
                .OrderBy(t => t.FechaLimite)
                .ToList();

            return Json(tickets);
        } */

        public IActionResult Index()
        {
            var ahora = DateTime.Now;

            var tickets = _context.TicketsASeguir
                .Include(t => t.EstadoTicket)
                .Include(t => t.PrioridadTicket)
                .ToList();

            var ticketsEvaluables = tickets
                .Where(t => t.PrioridadTicket?.TiempoMaximoSolucionHoras != null)
                .ToList();

            var ticketsCerrados = ticketsEvaluables
                .Where(t => t.FechaCierre != null)
                .ToList();

            var ticketsAbiertos = ticketsEvaluables
                .Where(t => t.FechaCierre == null)
                .ToList();

            var vencidos = ticketsAbiertos.Count(t =>
                ahora > t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value));

            var proximosVencer = ticketsAbiertos.Count(t =>
            {
                var fechaLimite = t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value);
                var horasRestantes = (fechaLimite - ahora).TotalHours;

                return horasRestantes > 0 && horasRestantes <= 4;
            });

            var dentroSla = ticketsAbiertos.Count(t =>
                ahora <= t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value));

            var cerradosCumplieron = ticketsCerrados.Count(t =>
                t.FechaCierre <= t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value));

            var porcentajeCumplimiento = ticketsEvaluables.Count == 0
                ? 0
                : Math.Round(((decimal)(dentroSla + cerradosCumplieron) / ticketsEvaluables.Count) * 100, 2);

            var porPrioridad = ticketsEvaluables
                .GroupBy(t => t.PrioridadTicket!.DescPrioridad)
                .Select(g => new
                {
                    Prioridad = g.Key,
                    Total = g.Count(),
                    Vencidos = g.Count(t =>
                        t.FechaCierre == null &&
                        ahora > t.FechaTicket.AddHours(t.PrioridadTicket!.TiempoMaximoSolucionHoras!.Value))
                })
                .ToList();

            ViewBag.TotalTickets = tickets.Count;
            ViewBag.TicketsVencidos = vencidos;
            ViewBag.ProximosVencer = proximosVencer;
            ViewBag.DentroSLA = dentroSla;
            ViewBag.PorcentajeCumplimiento = porcentajeCumplimiento;

            ViewBag.Prioridades = porPrioridad.Select(x => x.Prioridad).ToList();
            ViewBag.TotalPorPrioridad = porPrioridad.Select(x => x.Total).ToList();
            ViewBag.VencidosPorPrioridad = porPrioridad.Select(x => x.Vencidos).ToList();

            return View();
        }


        
    }
}