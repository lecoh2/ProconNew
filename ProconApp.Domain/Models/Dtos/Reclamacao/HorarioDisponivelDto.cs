using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class HorarioDisponivelDto
    {
        public DateTime DATAAUDIENCIA { get; set; }
        public TimeSpan? HORA { get; set; } 
    }
}
