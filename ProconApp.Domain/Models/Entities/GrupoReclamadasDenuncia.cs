using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamadasDenuncia
    {
        public Guid Id { get; set; }
        public Guid IdReclamada { get; set; }
        public Guid IdDenuncia { get; set; }
        public PessoaJuridica? PessoaJuridica { get; set; }
        public Denuncia? Denuncia { get; set; }
    }
}
