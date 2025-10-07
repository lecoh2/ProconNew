using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.AtendimentoStatus
{
    public class AtendimentoStatusResponseDto
    {
        public Guid? IdAtendimentoStatus { get; set; }
        public string? NomeStatus { get; set; }
    }
}
