using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Triagem
{
    public class TriagemUpdateRequestDto
    {
        public DateTime? DataAtualizacao { get; set; }
       // public DateTime? DataSaida { get; set; }
       // public int? TipoTriagem { get; set; }
        public string? Orientacao { get; set; }
       // public Guid? IdControleTriagem { get; set; }
        public Guid IdPessoa { get; set; }
        public Guid? IdEmpresa { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdTipoTriagem { get; set; }
        //public int? Codigo { get; set; }
        // public string? AnoBase { get; set; }
        // Inclua esses:
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }

        public string Observacoes { get; set; } = string.Empty;
        //#region Relacionamentos
        //public Status? Status { get; set; }
        //public PessoaFisicaResponseDto? Pessoa { get; set; }
        //public PessoaJuridicaResponseDto? Empresa { get; set; }  // Relacionamento com Pessoa Jurídica
        //public ControleTriagemResponseDto? ControleTriagem { get; set; }
        //public Usuario? Usuario { get; set; }
        //#endregion
    }
}
