using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamandasAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoFisico;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteJuridicaAtendimento;

namespace ProconApp.Domain.Models.Dtos.Atendimento
{
    public class AtendimentoRequestDto
    {
    
        public Guid? IdUsuario { get; set; }
        public Guid? IdArgigo { get; set; }
        public string? Fato { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? Prazo { get; set; }
        public string? Telefone { get; set; }
        public string? Protocolo { get; set; }

        #region Listas relacionadas     
        public List<GrupoReclamanteAtendimentoRequestDto> GrupoReclamantesAtendimentoRequest { get; set; } = new();
        public List<GrupoReclamanteAtendimentoPJRequestDto> GrupoReclamantesAtendimentoPJRequest { get; set; } = new();
        public List<GrupoReclamadasAtendimentoRequestDto> GrupoReclamadasAtendimentoRequest { get; set; } = new();
        public List<GrupoRepresentanteAtendimentoFisicoRequestDto> GrupoRepresentantesAtendimentoFisicoRequest { get; set; } = new();  
        public List<GrupoRepresentanteAtendimentoJuridicoRequestDto> GrupoRepresentantesAtendimentoJuridicoRequest { get; set; } = new();
        public List<GrupoArtigoAtendimentoRequestDto> GrupoArtigoAtendimentoRequest { get; set; } = new();

        #endregion
    }
}
