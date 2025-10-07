using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Usuario
    {
        public Guid IdUsuario { get; set; }
       
        public string? Login { get; set; }
        public string? Senha { get; set; }
        public DateTime? DatatCadastro { get; set; }
        public DateTime? DatatAtualizacao { get; set; }
      
        public Guid IdPessoa { get; set; }

        public Pessoa? Pessoa { get; set; }
        public Status? Status { get; set; }
        public ICollection<GrupoSetores> GrupoSetores { get; set; }
        public ICollection<GrupoNiveis> GrupoNiveis { get; set; }

    }


}
