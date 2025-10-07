using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Enums;

namespace ProconApp.Domain.Models.Entities
{
    public class Niveis
    {
        public Guid IdNivel { get; set; }
        public string? NomeNivel { get; set; }
        //public Status? Status { get; set; }

        public ICollection<GrupoNiveis> GrupoNiveis { get; set; } = new List<GrupoNiveis>();
    }



}
