using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class ReclamacaoAtualizadaRequest
    {
        public int? Codigo { get; set; }
      
        public string? AnoBase { get; set; }
    }
}
