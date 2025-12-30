using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.Pessoa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.GrupoReclamadaDenuncia
{
    public class GrupoReclamadasDenunciaResponseDto
    {
        public Guid IdReclamada { get; set; }
        public Guid IdAtendimento { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public PessoaJuridicaResponseDto PessoaJuridica { get; set; }
        public DenunciaResponseDto DenunciaResponseDto { get; set; }
    }
}
