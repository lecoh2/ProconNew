using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Entities
{
    public class TipoTriagem
    {
        public Guid? IdTipoTriagem { get; set; }
        public string? NomeTipoTriagem { get; set; }
        public Status? Status { get; set; }
        #region Relacionamentos
        public ICollection<Triagem> Triagem { get; set; }
        #endregion
    }
}
