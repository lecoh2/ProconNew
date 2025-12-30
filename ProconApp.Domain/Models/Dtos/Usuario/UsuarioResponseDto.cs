using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Fotos;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Dtos.usuario
{
    public class UsuarioResponseDto
    {
        public Guid IdUsuario { get; set; }
       
        public string? Login { get; set; }
        public string? NomeUsuario { get; set; }
        public string? Email { get; set; }
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
        public string? Genero { get; set; }
        public string? Senha { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
   
        public Guid IdPessoa { get; set; }
        [JsonIgnore]
        public PessoaFisica? Pessoa { get; set; }
        [JsonIgnore]
        public PessoaFisica? Reclamante { get; set; }
     
        public FotosResponseDto? Fotos{ get; set; }
        public Status? Status { get; set; }       
        public List<GrupoSetoresResponseDto> GrupoSetores { get; set; }
        public List<GrupoNiveisResponseDto> GrupoNiveis { get; set; }
    }
}
