using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento
{
    public class GrupoReclamantesAtendimentoPJResponseDto
    {
        public Guid IdReclamante { get; set; }
        public Guid IdAtendimento { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        public PessoaJuridicaResponseDto PessoaPJ { get; set; }
        public AtendimentoResponseDto AtendimentoResponseDto { get; set; }
    }
}
