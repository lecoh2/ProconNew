using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.ControleAta;
using ProconApp.Domain.Models.Dtos.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.AtaAudiencia
{
    public class AtaAudienciaHistoricoResponseDto
    {
        public Guid IdHistoricoAta { get; set; }
        public Guid IdAta { get; set; }
        public Guid IdUsuario { get; set; }
        public Guid IdAcordo { get; set; }
        public DateTime DataAlteracao { get; set; }
        public string TipoAlteracao { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;

        // Dados serializados em JSON (texto)
        public string DadosAntes { get; set; } = string.Empty;
        public string DadosDepois { get; set; } = string.Empty;

        // Dados serializados já desserializados para uso mais fácil no front-end
        public Dictionary<string, object>? DadosAntesObj { get; set; }
        public Dictionary<string, object>? DadosDepoisObj { get; set; }

        // Propriedades de navegação para facilitar informações relacionadas
        public UsuarioResponseDto? Usuario { get; set; }
        public AudienciaResponseDto? AudienciaResponse { get; set; }
        public ControleAtaResponseDto? ControleAta { get; set; }
        public AcordosResponseDto? Acordos { get; set; }
    }
}
