using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoReclamadasAtendimento
    {
        public Guid Id { get; set; }
        public Guid IdReclamada { get; set; }
        public Guid IdReclamacao { get; set; }
    
        public PessoaJuridica PessoaJuridica { get; set; }
        public Reclamacao Reclamacao{ get; set; }
        //public AtaAudiencia? AtaAudiencia { get; set; }
        //public Atendimento? Atendimento { get; set; }
    }
}
