using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Assembleias.Models
{
    public class Post
    {
         public int Id { get; set; }

        [Required, StringLength(2000)]
        public string Conteudo { get; set; } = string.Empty;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        [Required]
        public string AutorId { get; set; } = string.Empty;

        [ForeignKey(nameof(AutorId))]
        public ApplicationUser? Autor { get; set; }
    }
}