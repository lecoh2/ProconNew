using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.PaAdmin
{
    public class PaAdminRequestDto
    {
        public string? PaNumero { get; set; }
        public string? Ano { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdReclamacao { get; set; }
        public Guid? IdLocais { get; set; }
    }
}
