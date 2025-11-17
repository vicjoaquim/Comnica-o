using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Assembleias.Models
{
   public class ApplicationUser : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public string? Apartamento { get; set; }
        // Mantém um campo redundante para facilitar checks/relatórios
        public string TipoUsuario { get; set; } = "Morador"; // Administrador | Síndico | Morador
    }
}