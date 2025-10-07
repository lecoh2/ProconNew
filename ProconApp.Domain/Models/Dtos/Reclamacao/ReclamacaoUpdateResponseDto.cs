using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class ReclamacaoUpdateResponseDto
    {
        public Guid? IdReclamacao { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdControleReclamacao { get; set; }
        public string? Descricao { get; set; }
        public DateTime? DataReclamacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataAudiencia { get; set; }
        public string? Hora { get; set; }
        public int? Finalizar { get; set; }

        #region Relacionamentos

        public ControleReclamacaoResponseDto? ControleReclamacao { get; set; }
        public UsuarioResponseDto? Usuario { get; set; }
        public ICollection<GrupoReclamadasResponseDto> GrupoReclamadas { get; set; } = new List<GrupoReclamadasResponseDto>();
        public ICollection<GrupoReclamantesResponseDto> GrupoReclamantes { get; set; } = new List<GrupoReclamantesResponseDto>();
        // public TipoTriagem? TipoTriagem { get; set; }
        #endregion

    }
}
