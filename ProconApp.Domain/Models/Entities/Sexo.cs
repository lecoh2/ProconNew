using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Sexo
    {
        public Guid? IdSexo { get; set; }
        public string? NomeSexo { get; set; }
        #region Relacionamentos
        public List<Pessoa>? Pessoa { get; set; }
        #endregion
    }
}
