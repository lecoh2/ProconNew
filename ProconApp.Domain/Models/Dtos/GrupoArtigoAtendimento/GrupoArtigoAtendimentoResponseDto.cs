using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Pessoa;

namespace ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento
{
    public class GrupoArtigoAtendimentoResponseDto
    {
        public Guid? idArtigo { get; set; }
        public string? Titulo { get; set; }
        public Guid IdAtendimento { get; set; }     
        public ArtigoResponseDto ArtigoResponseDto { get; set; }
    }
}
