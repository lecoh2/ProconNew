using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class ReclamacaoResponseDto
    {
        public Guid? IdReclamacao { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public int? CodigoAtendimento { get; set; }
        public string? AnoBaseAtendimento { get; set; }
        public Guid? IdControleReclamacao { get; set; }
        public Guid? IdAtendimento { get; set; }
        public Guid? IdUsuario { get; set; }
        public string? Descricao { get; set; }
        public DateTime? DataAudiencia { get; set; }
        public DateTime? DataReclamacao { get; set; }
        public DateTime? DataAtendimento { get; set; }
        public string? Hora { get; set; }
        // Reclamantes
        public List<PessoaSimplesDto> GrupoReclamantesAtendimentoSimples { get; set; } = new();
        public List<string> GrupoReclamantesAtendimento { get; set; } = new();
        public List<string> GrupoReclamantesAtendimentoCpf { get; set; } = new();

        // Reclamadas
        public List<PessoaSimplesDto> GrupoReclamadasAtendimentoSimples { get; set; } = new();
        public List<string> GrupoReclamadasAtendimento { get; set; } = new();
        public List<string> GrupoReclamadasAtendimentoCnpj { get; set; } = new();

        // Representantes Físicos
        public List<PessoaSimplesDto> GrupoRepresentanteAtendimentoFisicoSimples { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoFisico { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoFisicoCpf { get; set; } = new();

        // Representantes Jurídicos
        public List<PessoaSimplesDto> GrupoRepresentanteAtendimentoJuridicaSimples { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoJuridica { get; set; } = new();
        public List<string> GrupoRepresentanteAtendimentoJuridicaCnpj { get; set; } = new();

        // Artigos
        public List<ArtigoSimplesDto> GrupoArtigosSimples { get; set; } = new();
        public List<string> GrupoArtigos { get; set; } = new();
        public List<string> Artigos { get; set; } = new();
        public List<string> IdArtigos { get; set; } = new();
        public string? Usuario { get; set; }
        public string? UsuarioAtendimento { get; set; }
        //public List<string> Representantes { get; set; } = new();
        //public List<string> CnpjRepresentantes { get; set; } = new();
   
        public bool JaVirouAudiencia { get; set; }
    }
}
