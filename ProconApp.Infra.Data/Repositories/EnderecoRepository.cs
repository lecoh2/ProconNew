using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    //public class EnderecoRepository : BaseRepositoryanti<Endereco>, IEnderecoRepository
    //{
    //}

    public class EnderecoRepository : BaseRepository<Endereco, Guid>, IEnderecoRepository
    {
        public EnderecoRepository(SqlServerContext context)
: base(context)
        {
        }

        public async Task<Endereco?> GetByPessoaIdAsync(Guid? idPessoa)
        {
            return await _context.Set<Endereco>()
                                 .FirstOrDefaultAsync(e => e.IdPessoa == idPessoa);
        }


    }
}
