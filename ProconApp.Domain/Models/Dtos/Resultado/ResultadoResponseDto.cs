using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Resultado
{
    public class ResultadoResponseDto
    {
        public Guid? IdResultado { get; set; }
        public string? NomeResultado { get; set; }
        //public int? Status { get; set; }
    }
}
