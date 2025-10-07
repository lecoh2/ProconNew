using ProconApp.Domain.Models.Dtos.ControleAta;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.AtaAudiencia
{
    public class AudienciaUpdateRequestDto
    {
        //  public
        public Guid? IdUsuario { get; set; }
        public Guid? IdAcordo { get; set; }        // Singular, se for único

        public DateTime? DataAtualizacao { get; set; }
        public string? Fato { get; set; }
        public DateTime? DataFinal { get; set; }
      //  public DateTime? DataCadastro { get; set; }
        public TimeSpan? Hora { get; set; }
        public int? Prazo { get; set; }             // Usar int para dias
        public int? Dias { get; set; }              // Talvez remover um dos dois
        public string? Observacoes { get; set; }
       
    }
}
