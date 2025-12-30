using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamantesAtendimento
    {
        public Guid Id { get; set; }
        public Guid IdReclamante { get; set; }
        public Guid IdAtendimento { get; set; }

        public PessoaFisica? PessoaFisica { get; set; }     
        public Atendimento Atendimento { get; set; } = null!;

    }
}
