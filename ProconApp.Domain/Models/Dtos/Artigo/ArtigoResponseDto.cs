using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Artigo

{
    public class ArtigoResponseDto
    {
        public Guid? IdArtigo{ get; set; }
        public string? Titulo { get; set; }
        public string? Texto { get; set; }
        public string? SubTitulo { get; set; }
    }
}
