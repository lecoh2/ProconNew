using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class ControleReclamacao
    {
        public Guid? IdControleReclamacao { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public DateTime? DataCadastro { get; set; }
        // 🔁 Navegação reversa:
        //public ICollection<Triagem>? Triagens { get; set; }
    }
}
