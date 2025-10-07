using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamantes
    {
        public Guid Id { get; set; }
        public Guid IdReclamante { get; set; }
        public Guid IdReclamacao { get; set; }

        public PessoaFisica? PessoaFisica { get; set; }
        public Reclamacao? Reclamacao { get; set; }
        //public AtaAudiencia? AtaAudiencia { get; set; }
    }
}
