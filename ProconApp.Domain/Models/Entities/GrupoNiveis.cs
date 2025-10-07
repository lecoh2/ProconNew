using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class GrupoNiveis
    {
        public Guid IdUsuario { get; set; }
        public Guid IdNivel { get; set; }

        public Usuario Usuario { get; set; }
        public Niveis Niveis{ get; set; }
       // public Niveis Nivel { get; set; }

    }
}
