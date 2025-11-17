using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assembleias.Models;
using Microsoft.AspNetCore.Identity;

namespace Assembleias.Data
{
    public static class IdentitySeeder
    {
        private static readonly string[] Roles = new[] { "Administrador", "Síndico", "Morador" };

        public static async Task SeedAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Roles
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Admin padrão
            var adminEmail = "admin@condominio.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    NomeCompleto = "Administrador Padrão",
                    TipoUsuario = "Administrador"
                };
                // senha simples p/ demo: troque em produção!
                var result = await userManager.CreateAsync(admin, "Admin@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Administrador");
                }
            }
        }
    }
}