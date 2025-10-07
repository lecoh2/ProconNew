using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class PaAdmin
    {
        public Guid? IdPa { get; set; }
        public string? PaNumero { get; set; }
        public string? Ano { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdLocais { get; set; }
        public Guid? IdReclamacao { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? Status { get; set; }
        #region Relacionamentos     
        public Usuario? Usuario { get; set; }
        public Locais? Locais { get; set; }
        public Reclamacao? Reclamacao { get; set; }
        #endregion
    }
}
