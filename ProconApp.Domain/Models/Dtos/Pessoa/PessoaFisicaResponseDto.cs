using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.Sexo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaFisicaResponseDto
    {
        public Guid IdPessoa { get; set; }
        public string? Nome { get; set; }
        public string? Profissao { get; set; }
        public string? Rg { get; set; }
        public string? Expeditor { get; set; }
        public string? Cpf { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public string? IdUsuario { get; set; }
        public string? Sexos { get; set; }

        #region Relacionamentos
        public SexoResponseDto? Sexo { get; set; } //  Relacionamento
        public EnderecoResponseDto? Endereco { get; set; }
        #endregion
    }
}
