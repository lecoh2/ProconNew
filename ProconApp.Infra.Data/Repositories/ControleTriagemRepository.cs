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
    public class ControleTriagemRepository : BaseRepository<ControleTriagem, Guid>, IControleTriagemRepository
    {
        public ControleTriagemRepository(SqlServerContext context)
: base(context)
        {
        }
        public async Task<int> GetAnoAtualAsync(int anoAtual)
        {
            return await _context.ControleTriagem
                .CountAsync(cv => cv.AnoBase == anoAtual.ToString());
        }
        public async Task<int> GetUltimoCodigolAsync(int anoAtual)
        {
            return await _context.ControleTriagem
                .Where(cv => cv.AnoBase == anoAtual.ToString())
                .OrderByDescending(cv => cv.DataCadastro)
                .Select(cv => (int)cv.Codigo)
                .FirstOrDefaultAsync();
        }

        public async Task<ControleTriagem> ObterRelatorioTriagem(int codigo, string anoBase)
        {
            return await _context.Set<ControleTriagem>()

        .FirstOrDefaultAsync(t => t.Codigo == codigo && t.AnoBase == anoBase);
        }
    }
}
