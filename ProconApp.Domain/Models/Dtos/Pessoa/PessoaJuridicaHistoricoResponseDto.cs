using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Dtos.usuario;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public class PessoaJuridicaHistoricoResponseDto
    {
       
            public Guid IdHistoricoPessoa { get; set; }
            public Guid IdPessoa { get; set; }
            public Guid? IdUsuario { get; set; }
            public DateTime DataAlteracao { get; set; }
            public string TipoAlteracao { get; set; }
            public string Observacoes { get; set; }
            public string DadosAntes { get; set; }
            public string DadosDepois { get; set; }

            public Dictionary<string, object>? DadosAntesObj { get; set; }
            public Dictionary<string, object>? DadosDepoisObj { get; set; }

           // public PessoaFisicaResponseDto? PessoaFisica { get; set; }
            public PessoaJuridicaResponseDto? PessoaJuridica { get; set; }
            public UsuarioResponseDto? Usuario { get; set; }
            public EnderecoResponseDto? Endereco { get; set; }

          //  public SexoResponseDto? Sexo { get; set; }
        }
    }

