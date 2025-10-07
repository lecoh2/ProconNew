using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.GrupodeSetores
{
    public class GrupoSetoresResponseDto
    {
        public Guid IdSetor { get; set; }
        public string? NomeSetor { get; set; }

       // public Guid IdNivel { get; set; }
       // public string? NomeNivel { get; set; }
    }
}
