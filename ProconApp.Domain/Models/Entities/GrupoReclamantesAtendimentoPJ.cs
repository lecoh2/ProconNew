using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamantesAtendimentoPJ
    {
        public Guid Id { get; set; }
        public Guid IdReclamante { get; set; }
        public Guid IdAtendimento { get; set; }

        public PessoaJuridica? PessoaPJ{ get; set; }
        public Atendimento Atendimento { get; set; } = null!;
    }
}
