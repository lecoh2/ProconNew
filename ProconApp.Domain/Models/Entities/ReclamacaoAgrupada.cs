using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class ReclamacaoAgrupada
    {
        public int Mes { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int Quantidade { get; set; }
    }
}
