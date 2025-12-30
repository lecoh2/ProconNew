using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoArtigoDenuncia;
using ProconApp.Domain.Models.Dtos.GrupoReclamadaDenuncia;
using ProconApp.Domain.Models.Dtos.GrupoReclamandasAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamanteDenuncia;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoFisico;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteJuridicaAtendimento;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Denuncia
{
    public class DenunciaRequestDto
    {
        public Guid IdPessoa { get; set; }
        public Guid? IdEmpresa { get; set; }
        public Guid? IdUsuario { get; set; }
        public DateTime? DataCadastro { get; set; }
        public string? Denuncia_Fato { get; set; }
        public List<GrupoReclamantesDenunciaRequestDto> GrupoReclamantesDenunciaRequest{ get; set; } = new();
        public List<GrupoReclamadasDenunciaRequestDto> GrupoReclamadasDenunciaRequest { get; set; } = new();
        public List<GrupoArtigoDenunciaRequestDto> GrupoArtigoDenunciaRequest { get; set; } = new();

    }
}
