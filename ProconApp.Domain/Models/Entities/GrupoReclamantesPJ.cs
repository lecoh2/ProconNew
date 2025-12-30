using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamantesPJ
    {
        public Guid Id { get; set; }
        public Guid IdReclamante { get; set; }
        public Guid IdReclamacao { get; set; }

        public PessoaJuridica? PessoaPJ{ get; set; }
        public Reclamacao? Reclamacao { get; set; }
    }
}
