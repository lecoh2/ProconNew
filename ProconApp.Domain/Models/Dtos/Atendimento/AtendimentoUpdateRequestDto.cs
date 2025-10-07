using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Atendimento
{
    public class AtendimentoUpdateRequestDto
    {
     
       
        public Guid? IdUsuario { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }     
        public string? Fato { get; set; }
        public DateTime? DataAtualizacao { get; set; }   
        public int? Prazo { get; set; }
        public string? Protocolo { get; set; } 
        public string? Observacoes { get; set; }
        public Guid? IdAtendimentoStatus { get; set; }

        
    }
}
