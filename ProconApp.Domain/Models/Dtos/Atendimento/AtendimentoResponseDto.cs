using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamandasAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoJuridico;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Atendimento
{
    public class AtendimentoResponseDto
    {
        public Guid? IdAtendimento { get; set; }
        public Guid? IdUsuario { get; set; }
        public string? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public Guid? IdControleAtendimento { get; set; }
        public Guid? IdAtendimentoStatus { get; set; }
        public string? Fato { get; set; }
        public string? Protocolo { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtaualizacao { get; set; }
        public DateTime? Prazo { get; set; }
        public string? NomeStatus { get; set; }
        // Reclamantes
        public List<PessoaSimplesDto> GrupoReclamantesAtendimentoSimples { get; set; } = new();
        public List<string> GrupoReclamantesAtendimento { get; set; } = new();
        public List<string> GrupoReclamantesAtendimentoCpf { get; set; } = new();

        public List<string> GrupoReclamantesAtendimentoCnpj { get; set; } = new();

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
    }
}
