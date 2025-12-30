using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Graficos
{
    public class UsuarioAtendimentoPorMesDto
    {
        public int Mes { get; set; }
        public Guid IdUsuario { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public string NomePessoaFisica { get; set; } = string.Empty;
        public int QuantidadeAtendimentos { get; set; }
        public int TotalAtendimentos { get; set; }
    }
}
