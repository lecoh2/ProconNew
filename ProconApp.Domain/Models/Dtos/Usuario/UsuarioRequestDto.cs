using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    public class UsuarioRequestDto
    {

        [MinLength(4, ErrorMessage = "Por favor, informe no mínimo {1} caracteres.")]
        [Required(ErrorMessage = "Por favor, informe o login seu login.")]
        public string? Login { get; set; }
        [MinLength(4, ErrorMessage = "Por favor, informe no mínimo {1} caracteres.")]
        [Required(ErrorMessage = "Por favor, informe a sua senha.")]

        public string? Senha { get; set; }
        public DateTime? DatatCadastro { get; set; }     
       // public Guid IdPessoa { get; set; }
        [JsonIgnore]
        public PessoaFisica? Pessoa { get; set; }
        // public Status? Status { get; set; }
        // public ICollection<GrupoAcesso> GrupoAcessos { get; set; }
       // public ICollection<GrupoSetoresRequestDto> GrupoSetores { get; set; }
        //public ICollection<GrupoNiveisRequestDto> GrupoNiveis { get; set; }

        public List<GrupoSetoresRequestDto>? GrupoSetores { get; set; } 
        public List<GrupoNiveisRequestDto>? GrupoNiveis { get; set; } 
    }
}
