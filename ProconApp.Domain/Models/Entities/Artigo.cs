using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Artigo
    {

        public Guid? IdArtigo { get; set; }
        public string? Titulo { get; set; }
        public string? Texto { get; set; }
        public string? SubTitulo { get; set; }

        // Relacionamento N:N
        // Relacionamento N:N
        public ICollection<GrupoArtigosAtendimento> GrupoArtigosAtendimento { get; set; }
            = new List<GrupoArtigosAtendimento>();
        public ICollection<GrupoArtigosDenuncia> GrupoArtigosDenuncia { get; set; }
         = new List<GrupoArtigosDenuncia>();
    }
}
