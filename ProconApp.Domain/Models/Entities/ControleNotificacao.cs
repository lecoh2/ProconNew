using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class ControleNotificacao
    {
        public Guid IdControleNotificacao { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public DateTime? DataCadastro { get; set; }
    }
}
