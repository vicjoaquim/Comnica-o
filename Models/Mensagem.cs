using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Assembleias.Models
{
    public class Mensagem
    {
        public int Id { get; set; }
        [Required]
        public string Conteudo { get; set; } = string.Empty;
        public DateTime DataEnvio { get; set; } = DateTime.Now;

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }

}