using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assembleias.Models
{
    public class ComunicacaoViewModel
    {
         public List<Mensagem> Mensagens { get; set; } = new();
        public List<Assembleia> Assembleias { get; set; } = new();
    }
}