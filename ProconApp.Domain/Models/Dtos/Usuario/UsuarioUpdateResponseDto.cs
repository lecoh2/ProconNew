using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.usuario
{
    public class UsurioUpdateResponseDto
    {
        public Guid IdUsuario { get; set; }       
        public string? Cpf { get; set; }
        public string? Login { get; set; }
        public string? Senha { get; set; }

        public DateTime? DatatAtualizacao { get; set; }

        public Guid IdPessoa { get; set; }
        [JsonIgnore]
        public PessoaFisica? Pessoa { get; set; }
        public Status? Status { get; set; }
      //  public ICollection<GrupoAcesso> GrupoAcessos { get; set; }
    }
}
