using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Triagem
{
    public class TriagemResponseDto
    {
        public Guid? IdTriagem { get; set; }
        public DateTime? DataChegada { get; set; }
        public DateTime? DataSaida { get; set; }
       // public int? TipoTriagem { get; set; }
        public string? Orientacao { get; set; }
        public Guid? IdControleTriagem { get; set; }
        public Guid? IdPessoa { get; set; }
        public Guid? IdEmpresa { get; set; }
        public Guid? IdUsuario { get; set; }

        #region Relacionamentos
       // public Status? Status { get; set; }

        public TipoTriagemResponseDto? TipoTriagem { get; set; }
        public PessoaFisicaResponseDto? Reclamante { get; set; }
        public PessoaJuridicaResponseDto? Empresa { get; set; }  // Relacionamento com Pessoa Jurídica
        public ControleTriagemResponseDto? ControleTriagem { get; set; }
      //  public Usuario? Usuario { get; set; }
        #endregion
    }
}

