using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Nivel
{
    public class NivelResponseDto
    {
        public Guid? IdNivel { get; set; }
        public string? NomeNivel { get; set; }
        //public int? Status { get; set; }
    }
}
