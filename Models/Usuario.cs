using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Assembleias.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string TipoUsuario { get; set; } = string.Empty; // Administrador, Síndico, Morador

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;

        public string NomeCompleto { get; set; } = string.Empty;
        public string? Cpf { get; set; }
        public string? Apartamento { get; set; }

        // Ligação opcional com condomínio
        public int? CondominioId { get; set; }
    }
}