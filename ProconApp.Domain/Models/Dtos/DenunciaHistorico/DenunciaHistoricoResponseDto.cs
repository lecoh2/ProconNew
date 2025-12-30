using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.Pessoa;

using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.TriagemHistorico
{
    public class DenunciaHistoricoResponseDto
    {
        public Guid IdHistoricoDenuncia { get; set; }
        public Guid IdDenuncia { get; set; } // no lugar de IdTriagem
        public Guid? IdPessoa { get; set; }
        public Guid? IdEmpresa { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdControleDenuncia { get; set; }
        public DateTime DataAtualizacao { get; set; }
        public string? Denuncia_Fato { get; set; }
        public string? Observacoes { get; set; }

        // Campos para armazenar dados completos
        public string DadosAntes { get; set; } // JSON puro
        public string DadosDepois { get; set; }

        // Propriedades para armazenar o JSON já deserializado
        public Dictionary<string, object>? DadosAntesObj { get; set; }
        public Dictionary<string, object>? DadosDepoisObj { get; set; }

        #region Relacionamentos
        public DenunciaResponseDto? Denuncia { get; set; }
        public UsuarioResponseDto? Usuario { get; set; }

        public PessoaFisicaResponseDto? Reclamante { get; set; }
        public PessoaJuridicaResponseDto? Empresa { get; set; }  // Relacionamento com Pessoa Jurídica
        public ControleDenunciaResponseDto? ControleDenuncia { get; set; }

        #endregion
    }
}
