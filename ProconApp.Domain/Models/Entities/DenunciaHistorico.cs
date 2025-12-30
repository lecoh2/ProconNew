using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class DenunciaHistorico
    {
        public Guid IdHistoricoDenuncia { get; set; }
        public Guid IdDenuncia{ get; set; } // no lugar de IdTriagem       
        public Guid? IdUsuario { get; set; }
        public DateTime DataAtualizacao { get; set; }
       
        public string? Observacoes { get; set; }
        // Campos para armazenar dados completos
        public string? DadosAntes { get; set; }
        public string? DadosDepois { get; set; }

        #region Relacionamentos
        public Denuncia? Denuncia { get; set; }
        public Usuario? Usuario { get; set; }
        public PessoaFisica? Reclamante { get; set; } // <- aqui é PessoaFisica
        public PessoaJuridica? Empresa { get; set; }       
        public ControleDenuncia? ControleDenuncia { get; set; }       
        public GrupoArtigosDenuncia? GrupoArtigosDenuncia { get; set; }

      

        #endregion
    }
}
