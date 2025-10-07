using System.Reflection;
using ProconApp.Domain.Models.Dtos.Endereco;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaFisicaRequestDto
    {
        public string? Nome { get; set; }
        public string? Profissao { get; set; }
        public string? Rg { get; set; }
        public string? Expeditor { get; set; }
        public string? Cpf { get; set; }
        public DateTime? DTCadastro { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public Guid? IdSexo { get; set; }
        public Guid? IdUsuario { get; set; }

        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Localidade { get; set; }
        public string? Uf { get; set; }
        public string? Cep { get; set; }
    }
}
