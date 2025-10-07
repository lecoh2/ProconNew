using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class HistoricoReclamacao
    {
        public string? Descricao { get; set; }
        public DateTime? DataReclamacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataAudiencia { get; set; }
        public string? Hora { get; set; }
        public int? Finalizar { get; set; }

        public List<string> Reclamadas { get; set; } = new();
        public List<string> Reclamantes { get; set; } = new();
        public List<string> Representantes { get; set; } = new();
    }
}
