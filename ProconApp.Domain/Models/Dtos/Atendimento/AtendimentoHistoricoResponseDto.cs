using ProconApp.Domain.Models.Dtos.ControleAtendimentos;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Atendimento
{
    public class AtendimentoHistoricoResponseDto
    {
       
            public Guid IdHistoricoAtendimento{ get; set; }
            public Guid IdAtendimento { get; set; }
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
            public AtendimentoResponseDto? Atendiemnto { get; set; }
            public ControleAtendimentoResponseDto? ControleAtendimento { get; set; }

        }
    }

