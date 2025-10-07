using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Graficos
{
    public class GraficoBarraReclamacaoDto
    {
        public int Mes { get; set; }          // 1 a 12
        public string Tipo { get; set; } = ""; // "Reclamação", "Denúncia", etc.
        public int Quantidade { get; set; }
    }
 
}
