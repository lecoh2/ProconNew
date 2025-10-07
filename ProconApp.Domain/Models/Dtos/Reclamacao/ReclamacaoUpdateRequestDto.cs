using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.Representantes;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.Reclamacao
{
    public class ReclamacaoUpdateRequestDto
    {


        public Guid? IdUsuario { get; set; }
        public string? Descricao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataAudiencia { get; set; }
        public TimeSpan? Hora { get; set; } // ALTERADO para TimeSpan
                                            //public int? Finalizar { get; set; }
        public string? Observacoes { get; set; }
        //public List<string>? Reclamadas { get; set; }
        //public List<string>? Reclamantes { get; set; }
        //public List<string>? Representantes { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
    }
}
