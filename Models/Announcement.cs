using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Assembleias.Models
{
     public enum AnnouncementTipo { Assembleia = 1, Aviso = 2 }

    public class Announcement
    {
        public int Id { get; set; }

        [Required, StringLength(140)]
        public string Titulo { get; set; } = string.Empty;

        [Required, StringLength(4000)]
        public string Texto { get; set; } = string.Empty;

        [Required]
        public AnnouncementTipo Tipo { get; set; }

        // Para assembleia (opcional em Aviso)
        public DateTime? DataReuniao { get; set; }

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Quem criou
        public string CriadoPorId { get; set; } = string.Empty;
    }
}