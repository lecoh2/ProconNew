using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public abstract class Pessoa
    {
        public Guid? IdPessoa { get; set; }
        public string? Nome { get; set; }
        public DateTime? DTCadastro { get; set; }
        public DateTime? DTAtualizacao { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public Guid? IdSexo { get; set; }

        // Novo campo para usuário que cadastrou a pessoa
        public Guid? IdUsuarioCadastro { get; set; }

        #region ENUMERADO STATUS
        public Status? Status { get; set; }
        #endregion

        #region Relacionamento
        public Usuario? Usuario { get; set; }            // Usuário vinculado
        public Usuario? UsuarioCadastro { get; set; }    // Usuário que cadastrou
        public Endereco? Endereco { get; set; }
        public Sexo? Sexo { get; set; }
        #endregion
    }

}

