using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.Representantes;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.PaAdmin
{
    public class PaAdminUpdateRequestDto
    {

        public string? PaNumero { get; set; } = string.Empty;
        public string? Ano { get; set; } = string.Empty;
        public Guid? IdUsuario { get; set; }
        public string? UsuarioNome { get; set; } = string.Empty;
        public Guid? IdReclamacao { get; set; }
        public Guid? IdLocais { get; set; }
        public string? NomeLocais { get; set; } = string.Empty;
      
        public string? Observacoes { get; set; }

    }
}
