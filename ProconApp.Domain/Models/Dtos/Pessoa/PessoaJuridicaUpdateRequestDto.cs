using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaJuridicaUpdateRequestDto
    {
        public string? Nome { get; set; }
        public string? Cnpj { get; set; }
        public string? InscricaoEstadual { get; set; }
        public string? InscricaoMunicipal { get; set; }
        public DateTime? DTCadastro { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public Guid? IdUsuario { get; set; }
        public string? Observacoes { get; set; }
        public EnderecoResponseDto? Endereco { get; set; }
        public UsuarioResponseDto? Usuario { get; set; }

    }
}
