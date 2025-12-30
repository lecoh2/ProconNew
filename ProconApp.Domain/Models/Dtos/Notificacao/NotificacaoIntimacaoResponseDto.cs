using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Notificacao
{
    public class NotificacaoIntimacaoResponseDto
    {
        public Guid? IdNotificacao { get; set; }
        public Guid? IdControleNotificacao { get; set; }
        public Guid? IdControleReclamacao { get; set; }
        public Guid? IdUsuario { get; set; }

        public TipoNotificacao? TipoNotificacao { get; set; }
        public string? Texto { get; set; }
        public string? NumeroProcesso { get; set; }
        public string? AnoProcesso { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public Guid? IdReclamacao { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? CodigoAtendimento { get; set; }
        public string? AnoBaseAtendimento { get; set; }
        public int? CodigoReclamacao { get; set; }
        public string? AnoBaseReclamacao{ get; set; }
        #region 
        public string? UsuarioNomeAtendimento { get; set; }
        public List<string> GrupoReclamantesAtendimento { get; set; } = new();
        public List<string> GrupoReclamantesAtendimentoCpf { get; set; } = new();
        public List<string> GrupoReclamadasAtendimento { get; set; } = new();
        public List<string> GrupoReclamadasAtendimentoCnpj { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoFisico { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoFisicoCpf { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoJuridica { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoJuridicaCnpj { get; set; } = new();
        public List<string> GrupoArtigos { get; set; } = new();
        public string? UsuarioAtendimento { get; set; }

        public string? Usuario { get; set; }
        #endregion
    }
}
