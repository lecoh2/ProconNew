using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.usuario
{
    public class UsuarioUpdateRequestDto
    {       
             
        public string? Login { get; set; }
        public string? Senha { get; set; }

        public DateTime? DatatAtualizacao { get; set; }

        public Guid IdPessoa { get; set; }
        [JsonIgnore]
        public PessoaFisica? Pessoa { get; set; }
       // public Status? Status { get; set; }
        public ICollection<GrupoSetoresRequestDto> GrupoSetores{ get; set; }
        public ICollection<GrupoNiveisRequestDto> GrupoNiveis { get; set; }
    }
}
