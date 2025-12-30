using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Atendimento
    {
        public Guid? IdAtendimento { get; set; }
        public Guid? IdUsuario { get; set; }

        //public Guid? IdResultado { get; set; }
        public Guid? IdControleAtendimento { get; set; }
        public Guid? IdAtendimentoStatus { get; set; }
        public string? Fato { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? Prazo { get; set; }

        public string? Protocolo { get; set; }
        public AtendimentoStatus? AtendimentoStatus { get; set; }

        #region Relacionamentos

        public ControleAtendimento? ControleAtendimento { get; set; }
        public Usuario? Usuario { get; set; }
        public Artigo? Artigo { get; set; }
        public ICollection<Artigo> GrupoArtigos { get; set; } = new List<Artigo>();
        public ICollection<GrupoReclamadasAtendimento> GrupoReclamadasAtendimento { get; set; } = new List<GrupoReclamadasAtendimento>();

        public ICollection<GrupoReclamantesAtendimento> GrupoReclamantesAtendimento { get; set; } = new List<GrupoReclamantesAtendimento>();
        public ICollection<GrupoReclamantesAtendimentoPJ> GrupoReclamantesAtendimentoPJ { get; set; } = new List<GrupoReclamantesAtendimentoPJ>();

        public ICollection<GrupoRepresentanteAtendimentoFisico> GrupoRepresentanteAtendimentoFisico { get; set; } = new List<GrupoRepresentanteAtendimentoFisico>();
        public ICollection<GrupoRepresentanteAtendimentoJuridico> GrupoRepresentanteAtendimentoJuridico { get; set; } = new List<GrupoRepresentanteAtendimentoJuridico>();
        // Navegação para os artigos relacionados

        public ICollection<GrupoArtigosAtendimento> GrupoArtigosAtendimento { get; set; } = new List<GrupoArtigosAtendimento>();


        #endregion
    }
}

