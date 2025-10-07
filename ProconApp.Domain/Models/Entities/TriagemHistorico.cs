using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class TriagemHistorico
    {
        public Guid IdHistoricoTriagem { get; set; }
        public Guid IdTriagem { get; set; } // no lugar de IdTriagem
        public Guid? IdPessoa { get; set; }
        public Guid? IdEmpresa { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdTipoTriagem { get; set; }
        public Guid? IdControleTriagem { get; set; }
        public DateTime DataAtualizacao { get; set; }
        public string? Orientacao { get; set; }
        public string? Observacoes { get; set; }

        // Campos para armazenar dados completos
        public string? DadosAntes { get; set; }
        public string? DadosDepois { get; set; }

        #region Relacionamentos
        public Triagem? Triagem { get; set; }
        public Usuario? Usuario { get; set; }
        public PessoaFisica? Reclamante { get; set; } // <- aqui é PessoaFisica
        public PessoaJuridica? Empresa { get; set; }       
        public ControleTriagem? ControleTriagem{ get; set; }       
        public TipoTriagem? TipoTriagem { get; set; }

      

        #endregion
    }
}
