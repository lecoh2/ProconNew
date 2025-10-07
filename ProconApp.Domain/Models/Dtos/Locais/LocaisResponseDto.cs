using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Locais
{
    public class LocaisResponseDto
    {
        public Guid? IdLocais { get; set; }
        public string? NomeLocalizacao { get; set; }
    }
}
