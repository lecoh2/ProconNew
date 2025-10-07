using System.Reflection;
using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.usuario;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaFisicaUpdateRequestDto
    {
        public string? Nome { get; set; }
        public string? Profissao { get; set; }
        public string? Rg { get; set; }
        public string? Expeditor { get; set; }
        public string? Cpf { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public Guid? IdSexo { get; set; }
        public Guid? IdUsuario { get; set; }
        public string? Observacoes { get; set; }
        public EnderecoResponseDto? Endereco { get; set; }
        public UsuarioResponseDto? Usuario { get; set; }
    }
}
