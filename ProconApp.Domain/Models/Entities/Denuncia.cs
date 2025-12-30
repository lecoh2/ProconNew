using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Denuncia
    {
        public Guid? IdDenuncia { get; set; }
        public Guid? IdControleDenuncia { get; set; }
        public Guid? IdUsuario{ get; set; } 
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string? Denuncia_Fato { get; set; }  

        #region Relacionamentos
 
        public ControleDenuncia? ControleDenuncia{ get; set; }
        public Usuario? Usuario { get; set; }

        public ICollection<GrupoReclamadasDenuncia> GrupoReclamadasDenuncia { get; set; } = new List<GrupoReclamadasDenuncia>();

        public ICollection<GrupoReclamantesDenuncia> GrupoReclamantesDenuncia { get; set; } = new List<GrupoReclamantesDenuncia>();

        public ICollection<GrupoArtigosDenuncia> GrupoArtigosDenuncia { get; set; } = new List<GrupoArtigosDenuncia>();

        #endregion
    }
}

