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
    public class ReclamacaoHistoricoRepository : BaseRepository<ReclamacaoHistorico, Guid>, IReclamacaoHistoricoRepository
    {
        public ReclamacaoHistoricoRepository(SqlServerContext context)
: base(context)
        {

        }

        public async Task<List<ReclamacaoHistorico>> GetReclamacaoHistoricoComRelacionamentosAsync(Guid id)
        {
            return await _context.Set<ReclamacaoHistorico>()

              .Include(h => h.Usuario)
                  .ThenInclude(u => u.Pessoa)
              .Include(h => h.Reclamacao)

                  .ThenInclude(r => r.ControleReclamacao)
                   .Include(h => h.Reclamacao)
                   .ThenInclude(a => a.GrupoReclamadasAtendimento)
    .Include(h => h.Reclamacao)
        .ThenInclude(a => a.GrupoReclamantesAtendimento)
    .Include(h => h.Reclamacao)
        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
    .Include(h => h.Reclamacao)
        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
    .Include(h => h.Reclamacao)
        .ThenInclude(a => a.GrupoArtigos)

              .Where(h => h.IdReclamacao == id)
              .OrderByDescending(h => h.DataAlteracao)
              .ToListAsync();


        }



    }
}
