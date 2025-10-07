using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Entities
{
    public class AtaAudiencia
    {
        public Guid? IdAta { get; set; }
        public Guid? IdControleAta { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdAcordo { get; set; }
        public Guid? IdSetores { get; set; }
        public Guid? IdReclamacao { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string? Fato { get; set; }
        public DateTime? Prazo { get; set; }
        public int? Dias {get;set;}
        public DateTime? DataFinal { get; set; }
        public TimeSpan? Hora { get; set; }
        #region Relacionamentos

        public ControleAta? ControleAta { get; set; }
        public Usuario? Usuario { get; set; }
        public Acordos? Acordos { get; set; }
        public Setor? Setor { get; set; }
        public Reclamacao? Reclamacao { get; set; }
       
        //public ICollection<GrupoReclamadas> GrupoReclamadas { get; set; } = new List<GrupoReclamadas>();
       
        //public ICollection<GrupoReclamantes> GrupoReclamantes { get; set; } = new List<GrupoReclamantes>();
       
        //public ICollection<Representantes> Representantes { get; set; } = new List<Representantes>();
        #endregion
    }
}
