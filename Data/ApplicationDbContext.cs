using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaSeguimientoTickets.Models;

namespace SistemaSeguimientoTickets.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TicketASeguir> TicketsASeguir { get; set; }
        public DbSet<EstadoTicket> EstadoTicket { get; set; }
        public DbSet<PrioridadTicket> PrioridadTicket { get; set; }
        public DbSet<HistorialTicket> HistorialTicket { get; set; }

        public DbSet<ProductoModulo> ProductoModulo { get; set; }
        
    }
}