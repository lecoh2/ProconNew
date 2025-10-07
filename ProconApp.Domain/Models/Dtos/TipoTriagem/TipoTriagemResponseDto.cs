using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.TipoTriagem
{
    public class TipoTriagemResponseDto
    {
        public Guid? IdTipoTriagem { get; set; }
        public string? NomeTipoTriagem { get; set; }
    }
}
