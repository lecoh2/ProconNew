using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Setor  
    {
        public Guid IdSetor { get; set; }
        public string? NomeSetor { get; set; }

        public ICollection<GrupoSetores> GrupoSetores { get; set; } = new List<GrupoSetores>();

    }

}
