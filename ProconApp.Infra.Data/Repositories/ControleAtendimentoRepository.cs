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
    public class ControleAtendimentoRepository : BaseRepository<ControleAtendimento, Guid>, IControleAtendimentoRepository
    {
        public ControleAtendimentoRepository(SqlServerContext context)
: base(context)
        {
        }

        public async Task<int> GetAnoAtualAsync(int anoAtual)
        {
            return await _context.ControleAtendimento
                .CountAsync(cv => cv.AnoBase == anoAtual.ToString());
        }


        public async Task<int> GetUltimoCodigolAsync(int anoAtual)
        {
            return await _context.ControleAtendimento
                .Where(cv => cv.AnoBase == anoAtual.ToString())
                .MaxAsync(cv => (int?)cv.Codigo) ?? 0;  // Retorna 0 se não houver registros
        }

    }
}
