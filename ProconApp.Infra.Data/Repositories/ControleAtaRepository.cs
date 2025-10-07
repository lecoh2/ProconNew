using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class ControleAtaRepository : BaseRepository<ControleAta, Guid>, IControleAtaRepository
    {
        public ControleAtaRepository(SqlServerContext context)
: base(context)
        {
        }

        public async Task<int> GetAnoAtualAsync(int anoAtual)
        {
            return await _context.ControleAta
                .CountAsync(cv => cv.AnoBase == anoAtual.ToString());
        }

        public async Task<int> GetUltimoCodigolAsync(int anoAtual)
        {
             return await _context.ControleAta
                .Where(cv => cv.AnoBase == anoAtual.ToString())
                .OrderByDescending(cv => cv.DataCadastro)
                .Select(cv => (int)cv.Codigo)
                .FirstOrDefaultAsync();
        }
    }
}
