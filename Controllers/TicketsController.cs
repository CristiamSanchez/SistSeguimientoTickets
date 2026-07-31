using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaSeguimientoTickets.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaSeguimientoTickets.Models;
using Microsoft.AspNetCore.Authorization;
using SistemaSeguimientoTickets.Services;
using ClosedXML.Excel;

namespace SistemaSeguimientoTickets.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly TicketService _ticketService;
        public TicketsController(ApplicationDbContext context, TicketService ticketService)
        {
            _context = context;
            _ticketService = ticketService;
        }

        public IActionResult TestConexion()
        {
            var cantidadEstados = _context.EstadoTicket.Count();

            return Content($"Estados encontrados: {cantidadEstados}");
        }

        public IActionResult Index(string? busqueda, int? idEstado, int? idPrioridad, DateTime? fechaDesde, DateTime? fechaHasta, string? solicitante, string? semaforoSLA)
        {
            ViewBag.Estados = _context.EstadoTicket
                .Where(e => e.Activo)
                .OrderBy(e => e.DescEstado)
                .ToList();

            ViewBag.Prioridades = _context.PrioridadTicket
                .Where(p => p.Activo)
                .OrderBy(p => p.DescPrioridad)
                .ToList();

            ViewBag.Busqueda = busqueda;
            ViewBag.IdEstado = idEstado;
            ViewBag.IdPrioridad = idPrioridad;
            ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
            ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");
            ViewBag.Solicitante = solicitante;
            ViewBag.SemaforoSLA = semaforoSLA;
            
            var tickets = _ticketService.ObtenerTicketsFiltrados(
                                                                    busqueda,
                                                                    idEstado,
                                                                    idPrioridad,
                                                                    fechaDesde,
                                                                    fechaHasta,
                                                                    solicitante,
                                                                    semaforoSLA);

            return View(tickets);
        }

       [Authorize]
        public IActionResult ExportarExcel(string? busqueda, int? idEstado, int? idPrioridad, DateTime? fechaDesde, DateTime? fechaHasta, string? solicitante, string? semaforoSLA)
        {
            var tickets = _ticketService.ObtenerTicketsFiltrados(
                busqueda,
                idEstado,
                idPrioridad,
                fechaDesde,
                fechaHasta,
                solicitante,
                semaforoSLA);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Tickets");

            worksheet.Cell(1, 1).Value = "Número Ticket";
            worksheet.Cell(1, 2).Value = "Asunto";
            worksheet.Cell(1, 3).Value = "Descripción";
            worksheet.Cell(1, 4).Value = "Creado Por";
            worksheet.Cell(1, 5).Value = "Estado";
            worksheet.Cell(1, 6).Value = "Prioridad";
            worksheet.Cell(1, 7).Value = "Fecha Ticket";
            worksheet.Cell(1, 8).Value = "Primera Respuesta";
            worksheet.Cell(1, 9).Value = "Fecha Cierre";
            worksheet.Cell(1, 10).Value = "Observaciones";
            worksheet.Cell(1, 11).Value = "Solicitante";
            worksheet.Cell(1, 12).Value = "Enlace de Referencia";
            worksheet.Cell(1, 13).Value = "Producto/Módulo";
            worksheet.Cell(1, 14).Value = "Semáforo SLA";
            var fila = 2;

            foreach (var ticket in tickets)
            {
                worksheet.Cell(fila, 1).Value = ticket.NumeroTicket;
                worksheet.Cell(fila, 2).Value = ticket.Asunto;
                worksheet.Cell(fila, 3).Value = ticket.DescTicket;
                worksheet.Cell(fila, 4).Value = ticket.NomCreoTicket;
                worksheet.Cell(fila, 5).Value = ticket.EstadoTicket?.DescEstado;
                worksheet.Cell(fila, 6).Value = ticket.PrioridadTicket?.DescPrioridad;
                worksheet.Cell(fila, 7).Value = ticket.FechaTicket;
                worksheet.Cell(fila, 8).Value = ticket.FechaPrimeraRespuesta;
                worksheet.Cell(fila, 9).Value = ticket.FechaCierre;
                worksheet.Cell(fila, 10).Value = ticket.Observaciones;
                worksheet.Cell(fila, 11).Value = ticket.Solicitante;
                worksheet.Cell(fila, 12).Value = ticket.EnlaceReferencia;
                worksheet.Cell(fila, 13).Value = ticket.ProductoModulo?.NombreProductoModulo;
                worksheet.Cell(fila, 14).Value = _ticketService.ObtenerSemaforoSLA(ticket);
                fila++;
            }

            var rango = worksheet.Range(1, 1, 1, 14);
            rango.Style.Font.Bold = true;
            rango.Style.Fill.BackgroundColor = XLColor.LightGray;

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var contenido = stream.ToArray();

            return File(
                contenido,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Tickets_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            );
        }
       

        [Authorize(Roles = "SUPER_ADMIN,ADMINISTRADOR")]
        public IActionResult Create()
        {
            ViewBag.Estados = new SelectList(_context.EstadoTicket.Where(e => e.Activo), "IdEstado", "DescEstado");
            ViewBag.Prioridades = new SelectList(_context.PrioridadTicket.Where(p => p.Activo), "IdPrioridad", "DescPrioridad");
            ViewBag.ProductosModulos = new SelectList(_context.ProductoModulo.Where(p => p.Activo), "IdProductoModulo", "NombreProductoModulo");
            ViewBag.SemaforosSLA = new SelectList(new List<string> { "Rojo", "Amarillo", "Verde", "Finalizado", "Sin SLA" });
            //ViewBag.SemaforoSLA = semaforoSLA;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SUPER_ADMIN,ADMINISTRADOR")]
        public IActionResult Create(TicketASeguir ticket)
        {
            if (_context.TicketsASeguir.Any(t => t.NumeroTicket == ticket.NumeroTicket))
            {
                ModelState.AddModelError("NumeroTicket", "Ya existe un ticket registrado con este número.");
            }

            if (ModelState.IsValid)
            {
                ticket.FechaCreacion = DateTime.Now;
                ticket.UsuarioCreacion = User.Identity?.Name ?? "Sistema";

                _context.TicketsASeguir.Add(ticket);
                _context.SaveChanges();

                _context.HistorialTicket.Add(new HistorialTicket
                {
                    IdTicket = ticket.Id,
                    IdEstadoAnterior = null,
                    IdEstadoNuevo = ticket.IdEstado,
                    Comentario = "Creación inicial del ticket",
                    FechaCambio = DateTime.Now,
                    UsuarioCambio = ticket.UsuarioCreacion
                });

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Estados = new SelectList(_context.EstadoTicket.Where(e => e.Activo), "IdEstado", "DescEstado", ticket.IdEstado);
            ViewBag.Prioridades = new SelectList(_context.PrioridadTicket.Where(p => p.Activo), "IdPrioridad", "DescPrioridad", ticket.IdPrioridad);
            ViewBag.ProductosModulos = new SelectList(_context.ProductoModulo.Where(p => p.Activo), "IdProductoModulo", "NombreProductoModulo", ticket.IdProductoModulo);

            return View(ticket);
        }

        public IActionResult Details(int id)
        {
            var ticket = _context.TicketsASeguir
                .Include(t => t.EstadoTicket)
                .Include(t => t.PrioridadTicket)
                .Include(t => t.ProductoModulo)
                .FirstOrDefault(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            ViewBag.Historial = _context.HistorialTicket
                .Include(h => h.EstadoNuevo)
                .Where(h => h.IdTicket == id)
                .OrderByDescending(h => h.FechaCambio)
                .ToList();

            ViewBag.ProductosModulos = new SelectList(_context.ProductoModulo.Where(pm => pm.Activo), "IdProductoModulo", "NombreProductoModulo", ticket.IdProductoModulo);

            return View(ticket);
        }

        [Authorize(Roles = "SUPER_ADMIN,ADMINISTRADOR")]
        public IActionResult Edit(int id)
        {
            var ticket = _context.TicketsASeguir.Find(id);

            if (ticket == null)
            {
                return NotFound();
            }

            ViewBag.Estados = new SelectList(_context.EstadoTicket.Where(e => e.Activo), "IdEstado", "DescEstado", ticket.IdEstado);
            ViewBag.Prioridades = new SelectList(_context.PrioridadTicket.Where(p => p.Activo), "IdPrioridad", "DescPrioridad", ticket.IdPrioridad);
            ViewBag.ProductosModulos = new SelectList(_context.ProductoModulo.Where(pm => pm.Activo), "IdProductoModulo", "NombreProductoModulo", ticket.IdProductoModulo);
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SUPER_ADMIN,ADMINISTRADOR")]
        public IActionResult Edit(int id, TicketASeguir ticket, string? comentarioCambio)
        {
            if (id != ticket.Id)
            {
                return NotFound();
            }

            var ticketActual = _context.TicketsASeguir.AsNoTracking().FirstOrDefault(t => t.Id == id);

            if (ticketActual == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var estadoAnterior = ticketActual.IdEstado;

                ticket.FechaCreacion = ticketActual.FechaCreacion;
                ticket.UsuarioCreacion = ticketActual.UsuarioCreacion;

                ticket.FechaModificacion = DateTime.Now;
                ticket.UsuarioModificacion = User.Identity?.Name ?? "Sistema";

                var estadoNuevo = _context.EstadoTicket
                    .FirstOrDefault(e => e.IdEstado == ticket.IdEstado)?
                    .DescEstado?
                    .Trim()
                    .ToLower();

                if ((estadoNuevo == "en proceso" || estadoNuevo == "en proceso ") 
                    && ticket.FechaPrimeraRespuesta == null)
                {
                    ticket.FechaPrimeraRespuesta = DateTime.Now;
                }

                if ((estadoNuevo == "respondido" || estadoNuevo == "resuelto" || estadoNuevo == "resuelta") 
                    && ticket.FechaResolucion == null)
                {
                    ticket.FechaResolucion = DateTime.Now;
                }

                if ((estadoNuevo == "cerrado" || estadoNuevo == "cerrada") 
                    && ticket.FechaCierre == null)
                {
                    ticket.FechaCierre = DateTime.Now;
                }

                _context.Update(ticket);
                _context.SaveChanges();

                if (estadoAnterior != ticket.IdEstado)
                {
                    _context.HistorialTicket.Add(new HistorialTicket
                    {
                        IdTicket = ticket.Id,
                        IdEstadoAnterior = estadoAnterior,
                        IdEstadoNuevo = ticket.IdEstado,
                        Comentario = comentarioCambio ?? "Cambio de estado del ticket",
                        FechaCambio = DateTime.Now,
                        UsuarioCambio = ticket.UsuarioModificacion
                    });

                    _context.SaveChanges();
                }

                return RedirectToAction(nameof(Details), new { id = ticket.Id });
            }

            ViewBag.Estados = new SelectList(_context.EstadoTicket.Where(e => e.Activo), "IdEstado", "DescEstado", ticket.IdEstado);
            ViewBag.Prioridades = new SelectList(_context.PrioridadTicket.Where(p => p.Activo), "IdPrioridad", "DescPrioridad", ticket.IdPrioridad);
            ViewBag.ProductosModulos = new SelectList(_context.ProductoModulo.Where(pm => pm.Activo), "IdProductoModulo", "NombreProductoModulo", ticket.IdProductoModulo);
            return View(ticket);
        }

    }
}