using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IEnderecoRepository : IBaseRepository<Endereco, Guid>
    {
        Task<Endereco?> GetByPessoaIdAsync(Guid? idPessoa);
    }
}
