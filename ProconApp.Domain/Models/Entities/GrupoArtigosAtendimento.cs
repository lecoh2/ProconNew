using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoArtigosAtendimento
    {
        public Guid Id { get; set; }
        public Guid IdArtigo { get; set; }
        public Guid IdAtendimento { get; set; }


        public Artigo? Artigo { get; set; }
        public Atendimento? Atendimento { get; set; }
    }
}

