using ProconApp.Domain.Models.Dtos.ControleAtendimentos;
using ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamandasAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoFisico;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteJuridicaAtendimento;
using ProconApp.Domain.Models.Dtos.Resultado;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Atendimento
{
    public class AtendimentoUpdateResponseDto
    {

        public Guid? IdUsuario { get; set; }
        //  public Guid? IdResultado { get; set; }
        public Guid? IdArgigo { get; set; }
        public Guid? IdControle { get; set; }
        public string? Fato { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? Prazo { get; set; }
        public string? Protocolo { get; set; }

        #region Relacionamentos

        public ControleAtendimentoResponseDto? ControleAtendimento { get; set; }
        public UsuarioResponseDto? UsuarioResponseDto { get; set; }
        public ResultadoResponseDto? ResultadoResponseDto { get; set; }

         public ICollection<GrupoReclamantesAtendimentoResponseDto> GrupoReclamantesAtendimento { get; set; } = new List<GrupoReclamantesAtendimentoResponseDto>();
       public ICollection<GrupoReclamadasAtendimentoRequestDto> GrupoReclamadasAtendimento { get; set; } = new List<GrupoReclamadasAtendimentoRequestDto>();
       
        public ICollection<GrupoRepresentanteAtendimentoFisicoRequestDto> GrupoRepresentanteAtendimentoFisico { get; set; } = new List<GrupoRepresentanteAtendimentoFisicoRequestDto>();
      
        public ICollection<GrupoRepresentanteAtendimentoJuridicoRequestDto> GrupoRepresentanteAtendimentoJuridico { get; set; } = new List<GrupoRepresentanteAtendimentoJuridicoRequestDto>();
       
        public ICollection<GrupoArtigoAtendimentoResponseDto> GrupoArtigoAtendimento { get; set; } = new List<GrupoArtigoAtendimentoResponseDto>();

        #endregion
    }
}
