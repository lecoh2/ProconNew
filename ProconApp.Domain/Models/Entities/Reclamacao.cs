using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Reclamacao
    {
        public Guid? IdReclamacao { get; set; }      
        public Guid? IdUsuario { get; set; }
        public Guid? IdControleReclamacao { get; set; }
        public Guid? IdAtendimento { get; set; }
        public string? Descricao { get; set; }
        public DateTime? DataReclamacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataAudiencia { get; set; }
        public TimeSpan? Hora { get; set; }
        public int? Finalizar { get; set; }

        #region Relacionamentos
       
        public ControleReclamacao? ControleReclamacao { get; set; }
        public Usuario? Usuario { get; set; }
        public Atendimento? Atendimento { get; set; }

        public ICollection<Artigo> GrupoArtigos { get; set; } = new List<Artigo>();



        public ICollection<GrupoReclamadasAtendimento> GrupoReclamadasAtendimento { get; set; } = new List<GrupoReclamadasAtendimento>();

        public ICollection<GrupoReclamantesAtendimento> GrupoReclamantesAtendimento { get; set; } = new List<GrupoReclamantesAtendimento>();

        public ICollection<GrupoRepresentanteAtendimentoFisico> GrupoRepresentanteAtendimentoFisico { get; set; } = new List<GrupoRepresentanteAtendimentoFisico>();
        public ICollection<GrupoRepresentanteAtendimentoJuridico> GrupoRepresentanteAtendimentoJuridico { get; set; } = new List<GrupoRepresentanteAtendimentoJuridico>();
        // Navegação para os artigos relacionados

        public ICollection<GrupoArtigosAtendimento> GrupoArtigosAtendimento { get; set; } = new List<GrupoArtigosAtendimento>();

        // public TipoTriagem? TipoTriagem { get; set; }
        #endregion

    }
}
