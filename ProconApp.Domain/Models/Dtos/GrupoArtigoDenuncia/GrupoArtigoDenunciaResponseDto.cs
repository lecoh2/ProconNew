using ProconApp.Domain.Models.Dtos.Artigo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.GrupoArtigoDenuncia
{
    public class GrupoArtigoDenunciaResponseDto
    {
        public Guid? idArtigo { get; set; }
        public string? Titulo { get; set; }
        public Guid IdAtendimento { get; set; }
        public ArtigoResponseDto ArtigoResponseDto { get; set; }
    }
}
