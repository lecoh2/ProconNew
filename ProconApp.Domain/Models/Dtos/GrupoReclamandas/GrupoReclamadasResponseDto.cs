using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.GrupoReclamandas
{
    public class GrupoReclamadasResponseDto
    {
        public Guid IdReclamada { get; set; }
        public Guid IdReclamacao { get; set; }

        public PessoaJuridicaResponseDto PessoaJuridica { get; set; }
        public ReclamacaoResponseDto Reclamacao { get; set; }
    }
}
