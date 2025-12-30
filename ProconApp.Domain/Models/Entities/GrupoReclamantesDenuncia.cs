using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamantesDenuncia
    {
        public Guid Id { get; set; }
        public Guid IdReclamante { get; set; }
        public Guid IdDenuncia { get; set; }

        public PessoaFisica? PessoaFisica { get; set; }
        public Denuncia? Denuncia { get; set; }
    }
}
