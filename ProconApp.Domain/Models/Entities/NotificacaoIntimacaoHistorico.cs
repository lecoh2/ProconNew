using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class NotificacaoIntimacaoHistorico
    {
        public Guid IdHistoricoNotificacaoIntimacao { get; set; }
        public Guid IdNotificacao { get; set; }
        public Guid IdReclamacao { get; set; }
        public Guid IdUsuario { get; set; }
        public Guid IdControleNotificacao { get; set; }
        public DateTime DataAlteracao { get; set; }
        public string TipoAlteracao { get; set; }
        public string Observacoes { get; set; }


        // Armazena os dados serializados em JSON (como texto)
        public string DadosAntes { get; set; }
        public string DadosDepois { get; set; }

        // Propriedades de navegação, se usar EF
        public Usuario? Usuario { get; set; }
        public Reclamacao? Reclamacao { get; set; }
        public ControleNotificacao? ControleNotificacao { get; set; }
       
    }
}
