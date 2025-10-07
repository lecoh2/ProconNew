using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.Representantes;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class ReclamacaoRequestDto
    {
        public Guid? IdUsuario { get; set; }

        public string? Descricao { get; set; } 
        public DateTime? DataReclamacao { get; set; }
     //   public DateTime DataAtualizacao { get; set; }
        public DateTime? DataAudiencia { get; set; }
        public TimeSpan? Hora { get; set; } 
        public Guid? IdAtendimento { get; set; }
      //  public int Finalizar { get; set; }
        #region
        //public List<GrupoReclamanteRequestDto> GrupoReclamantesRequestDto { get; set; } = new();
        //public List<GrupoReclamadaRequestDto> GrupoReclamadasRequestDto { get; set; } = new();
        //public List<RepresentantesRequestDto> RepresentantesRequestDto { get; set; } = new();
        //public AtendimentoRequestDto AtendimentoRequestDto { get; set; }
        #endregion
    }
}
