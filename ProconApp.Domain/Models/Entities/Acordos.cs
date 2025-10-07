using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Acordos
    {
        public Guid? IdAcordo { get; set; }
        public string? NomeAcordo { get; set; }

        #region relacionamento
      //  public AtaAudiencia AtaAudiencia { get; set; }
        #endregion
    }
}
