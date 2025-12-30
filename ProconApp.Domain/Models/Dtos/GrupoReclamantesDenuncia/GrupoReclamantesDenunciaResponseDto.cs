using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.Pessoa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.GrupoReclamanteDenunciaRequestDto
{
    public class GrupoReclamantesDenunciaResponseDto
    {
        public Guid IdReclamante { get; set; }
        public Guid IdAtendimento { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public PessoaFisicaResponseDto PessoaFisica { get; set; }
        public DenunciaResponseDto DenunciaResponseDto { get; set; }
    }
}
