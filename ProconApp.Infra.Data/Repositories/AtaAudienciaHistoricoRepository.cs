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
    public class AtaAudienciaHistoricoRepository : BaseRepository<AtaAudienciaHistorico, Guid>, IAtaAudienciaHistoricoRepository
    {
        public AtaAudienciaHistoricoRepository(SqlServerContext context)
: base(context)
        {

        }

        public async Task<List<AtaAudienciaHistorico>> GetAtaAudienciaHistoricoComRelacionamentosAsync(Guid id)
        {
            var historicos = await _context.Set<AtaAudienciaHistorico>()
                .Include(h => h.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(h => h.AtaAudiencia)
                    .ThenInclude(a => a.ControleAta)
                .Include(h => h.Acordo)  // Inclui o acordo relacionado direto no histórico
                .Where(h => h.IdAta == id)
                .OrderByDescending(h => h.DataAlteracao)
                .ToListAsync();

            return historicos;
        }

    }
}