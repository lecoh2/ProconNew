using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;
namespace ProconApp.Infra.Data.Repositories
{
    public class PessoaHistoricoRepository : BaseRepository<PessoaHistorico, Guid>, IPessoaHistoricoRepository
    {
        public PessoaHistoricoRepository(SqlServerContext context) : base(context)
        {
        }
        public async Task<List<PessoaHistorico>> GetPessoaFisicaHistoricoComRelacionamentosAsync(Guid id)
        {
            return await _context.PessoaHistorico
                .Include(h => h.Usuario)
                .ThenInclude(h => h.Pessoa)
                .Include(h => (h.Pessoa as PessoaFisica).Sexo)
                .Include(h => (h.Pessoa as PessoaFisica).Endereco)
                .Where(h => h.Pessoa is PessoaFisica && h.IdPessoa == id)
                .OrderByDescending(h => h.DataAlteracao)
                .ToListAsync();
        }


        public async Task<List<PessoaHistorico>> GetPessoaJuridicaHistoricoComRelacionamentosAsync(Guid id)
        {
            return await _context.PessoaHistorico
                .Include(h => h.Usuario)
                 .ThenInclude(h => h.Pessoa)
                .Include(h => (h.Pessoa as PessoaJuridica).Endereco)
                .Where(h => h.Pessoa is PessoaJuridica && h.IdPessoa == id)
                .OrderByDescending(h => h.DataAlteracao)
                .ToListAsync();
        }

    }
}
