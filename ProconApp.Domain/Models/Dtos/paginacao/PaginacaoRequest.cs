using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.paginacao
{
    public class PaginacaoRequest
    {
        public int Pagina { get; set; } = 1; // Página inicial padrão
        public int TamanhoPagina { get; set; } = 10; // Tamanho padrão
    }
}
