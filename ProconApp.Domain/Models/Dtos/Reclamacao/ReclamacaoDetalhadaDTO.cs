using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.usuario;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class ReclamacaoDetalhadaDTO
    {
        public class ReclamacaoDetalhadaSimplesDTO // <- Nome novo
        {
            public string Codigo { get; set; }
            public int AnoBase { get; set; }
            public string Descricao { get; set; }
            public DateTime? DataAudiencia { get; set; }
            public TimeSpan? Hora { get; set; }

            public List<string> Reclamantes { get; set; } = new();
            public List<string> CpfReclamantes { get; set; } = new();

            public List<string> Reclamadas { get; set; } = new();
            public List<string> CnpjReclamadas { get; set; } = new();

            public string Usuario { get; set; }
        }

    }
}
