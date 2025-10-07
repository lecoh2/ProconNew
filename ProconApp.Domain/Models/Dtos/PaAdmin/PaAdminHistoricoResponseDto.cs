using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.Locais;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.usuario;

namespace ProconApp.Domain.Models.Dtos.PaAdmin
{
    public class PaAdminHistoricoResponseDto
    {
        public Guid IdHistoricoPaAdmin { get; set; }
        public string? PaNumero { get; set; }
        public string? Ano { get; set; }
        public Guid IdReclamacao { get; set; }
        public Guid IdUsuario { get; set; }
        public DateTime DataAlteracao { get; set; }
        public string TipoAlteracao { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;

        // Armazena os dados serializados em JSON (como texto)
        public string DadosAntes { get; set; } = string.Empty;
        public string DadosDepois { get; set; } = string.Empty;
        public Dictionary<string, object>? DadosAntesObj { get; set; }
        public Dictionary<string, object>? DadosDepoisObj { get; set; }
        // Propriedades de navegação, se usar EF
        public UsuarioResponseDto? Usuario { get; set; }
        public ReclamacaoResponseDto? Reclamacao { get; set; }
        public ControleReclamacaoResponseDto? ControleReclamacao { get; set; }
        public LocaisResponseDto? Locais { get; set; }

    }
}
