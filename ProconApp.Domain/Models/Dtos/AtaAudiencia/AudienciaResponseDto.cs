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
    public class AudienciaResponseDto
    {
        public Guid? IdAta { get; set; }
        public Guid? IdAtendimento { get; set; }
        public string? Codigo { get; set; }
        public int? CodigoReclamacao { get; set; }
        public string? AnoBaseReclamacao { get; set; }
        public int? CodigoAtendimento { get; set; }
        public string? AnoBaseAtendimento { get; set; }
        public string? AnoBase { get; set; }
        public string Fato { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Hora { get; set; }
        public Guid? IdReclamacao { get; set; }
        public Guid? IdAcordo { get; set; }
        public string? NomeAcordo { get; set; }
        public DateTime? Prazo { get; set; }
        public int? Dias { get; set; }
        public DateTime? DataCadastro { get; set; }
      public DateTime? DataAudiencia { get; set; }
        public List<string> Reclamantes { get; set; } = new();
        public List<string> CpfReclamantes { get; set; } = new();
        public List<string> Reclamadas { get; set; } = new();
        public List<string> CnpjReclamadas { get; set; } = new();
        public List<string> grupoReclamantesAtendimento { get; set; } = new();
        public List<string> grupoReclamantesAtendimentoCpf { get; set; } = new();
        public List<string> grupoReclamadasAtendimento { get; set; } = new();
   
        public List<string> grupoReclamadasAtendimentoCnpj { get; set; } = new();
        public List<string> grupoRepresentanteAtendimentoFisico { get; set; } = new();
        public List<string> grupoRepresentanteAtendimentoFisicoCpf { get; set; } = new();
        public List<string> grupoRepresentanteAtendimentoJuridica { get; set; } = new();
        public List<string> grupoRepresentanteAtendimentoJuridico { get; set; } = new();

        public List<string> grupoRepresentanteAtendimentoJuridicoCnpj { get; set; } = new();
        public List<string> grupoArtigos { get; set; } = new();
        public string Usuario { get; set; }
        public string Reclamacao { get; set; }
        public string Acordos  { get; set; }
        public ControleAtaRequestDto? ControleAta { get; set; }

    }
}
