using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Pessoa
{
    public  class PessoaCpfEmailNomeResponseDto
    {
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
    }
}
