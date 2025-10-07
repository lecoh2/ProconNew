using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Pessoa;

namespace ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoJuridico
{
    public class GrupoRepresentanteAtendimentoJuridicoResponseDto
    {

        public Guid IdReclamada { get; set; }
        public Guid IdAtendimento { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public PessoaJuridicaResponseDto PessoaJuridica { get; set; }
        public AtendimentoResponseDto AtendimentoResponseDto { get; set; }
    }
}
