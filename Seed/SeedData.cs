using Microsoft.AspNetCore.Identity;
using SistemaSeguimientoTickets.Models;

namespace SistemaSeguimientoTickets.Seed
{
    public static class SeedData
    {
        public static async Task Inicializar(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles =
            {
                "SUPER_ADMIN",
                "ADMINISTRADOR",
                "LECTURA",
                "AUDITORIA"
            };

            foreach (var rol in roles)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            string correoSuperAdmin = "superadmin@tickets.com";
            string passwordSuperAdmin = "Admin123";

            var usuario = await userManager.FindByEmailAsync(correoSuperAdmin);

            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = correoSuperAdmin,
                    Email = correoSuperAdmin,
                    NombreCompleto = "Super Administrador",
                    Activo = true,
                    EmailConfirmed = true,
                    FechaCreacion = DateTime.Now
                };

                var resultado = await userManager.CreateAsync(usuario, passwordSuperAdmin);

                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(usuario, "SUPER_ADMIN");
                }
            }
        }
    }
}