using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaJuridicaUpdateResponseDto
    {
        public Guid? IdPessoa { get; set; }
        public string? Nome { get; set; }
        public string? Cnpj { get; set; }
        public string? InscricaoEstadual { get; set; }
        public string? InscricaoMunicipal { get; set; }
        public DateTime? DTCadastro { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Localidade { get; set; }
        public string? Uf { get; set; }
        public string? Cep { get; set; }

    }
}
