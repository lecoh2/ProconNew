using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class AtaAudienciaHistorico
    {
        public Guid IdHistoricoAta { get; set; }
        public Guid IdAta { get; set; }
        public Guid IdUsuario { get; set; }
        public Guid IdAcordo { get; set; }
        public DateTime DataAlteracao { get; set; }
        public string TipoAlteracao { get; set; }  // e.g., "Atualização", "Criação", "Exclusão"
        public string Observacoes { get; set; }

        // Dados antes e depois da alteração, serializados em JSON
        public string DadosAntes { get; set; }
        public string DadosDepois { get; set; }

        // Propriedade de navegação para a audiência
        public AtaAudiencia AtaAudiencia { get; set; }

        // Propriedade de navegação para o usuário que fez a alteração
        public Usuario Usuario { get; set; }
        public Acordos Acordo { get; set; }
    }
}
