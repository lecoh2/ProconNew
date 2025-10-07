using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.AtaAudiencia
{
    public class AudienciaUpdateResponseDto
    {
        public Guid? IdUsuario { get; set; }
        public Guid? IdAcordos { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataFinal { get; set; }
        public TimeSpan? Hora { get; set; }
        public DateTime? Prazo { get; set; }
        public string Fato { get; set; }
        public string NomeAcordo { get; set; }
    }
}
