using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.ControleAta;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.Representantes;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Models.Dtos.AtaAudiencia
{
    public class AudienciaRequestDto
    {      
       
        public Guid? IdUsuario { get; set; }
        public Guid? IdAcordo { get; set; }
        public Guid? IdSetores { get; set; }
        public Guid? IdReclamacao { get; set; }
        public DateTime? DataCadastro { get; set; }
    
        public string? Fato { get; set; }
        public int? Prazo { get; set; }
        public DateTime? DataFinal { get; set; }
        public TimeSpan? Hora { get; set; }
        public int? Dias { get; set; }
        public int? FlagDiasUteis { get; set; } // 0 ou 1
        //#region Relacionamentos

        //public ControleAtaRequestDto? ControleAtaRequestDto { get; set; }
        //public UsuarioRequestDto? UsuarioRequestDto { get; set; }
        //public AcordosRequestDto? AcordosRequestDto { get; set; }
        //public Setor? Setor { get; set; }
        //public List<GrupoReclamanteRequestDto> GrupoReclamantesRequestDto { get; set; } = new();
        //public List<GrupoReclamadaRequestDto> GrupoReclamadasRequestDto { get; set; } = new();
        //public List<RepresentantesRequestDto> RepresentantesRequestDto { get; set; } = new();
        //#endregion
    }
}
