using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoArtigosDenuncia
    {
        public Guid Id { get; set; }
        public Guid IdArtigo { get; set; }
        public Guid IdDenuncia { get; set; }

        public Artigo? Artigo { get; set; }
        public Denuncia? Denuncia{ get; set; }
    }
}

