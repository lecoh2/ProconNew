using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.ErroPadrao
{
    public class ErroPadraoResponse
    {
        public string Mensagem { get; set; }
        public string? Detalhes { get; set; }
    }
}
