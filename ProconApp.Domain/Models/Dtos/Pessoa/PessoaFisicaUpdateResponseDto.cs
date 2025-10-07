using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Endereco;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaFisicaUpdateResponseDto
    {
        public Guid? IdPessoa { get; set; }
        public string? Nome { get; set; }
        public string? Profissao { get; set; }
        public string? Rg { get; set; }
        public string? Expeditor { get; set; }
        public string? Cpf { get; set; }
        public DateTime? DTAtualizacao { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public Guid? IdSexo { get; set; }
        public EnderecoResponseDto? Endereco { get; set; }
    }
}
