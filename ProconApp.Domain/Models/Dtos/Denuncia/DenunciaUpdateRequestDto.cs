using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Triagem
{
    public class DenunciaUpdateRequestDto
    {

        public Guid? IdUsuario { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public string? Denuncia_Fato { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Observacoes { get; set; } = string.Empty;

    }
}
