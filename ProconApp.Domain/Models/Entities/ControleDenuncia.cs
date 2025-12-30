using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class ControleDenuncia
    {
        public Guid? IdControleDenuncia { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public DateTime? DataCadastro { get; set; }
    }
}
