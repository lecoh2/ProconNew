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
    public class AtendimentoHistoricoRepository : BaseRepository<AtendimentoHistorico, Guid>, IAtendimentoHistoricoRepository
    {
        public AtendimentoHistoricoRepository(SqlServerContext context)
: base(context)
        {

        }

        public async Task<List<AtendimentoHistorico>> GetAtendimentoHistoricoComRelacionamentosAsync(Guid id)
        {
            return await _context.Set<AtendimentoHistorico>()
    .Include(h => h.Usuario)
        .ThenInclude(u => u.Pessoa)
    .Include(h => h.Atendimento)

        .ThenInclude(a => a.ControleAtendimento)
    .Include(h => h.Atendimento)

        .ThenInclude(a => a.GrupoReclamadasAtendimento)
    .Include(h => h.Atendimento)
        .ThenInclude(a => a.GrupoReclamantesAtendimento)
    .Include(h => h.Atendimento)
        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
    .Include(h => h.Atendimento)
        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
    .Include(h => h.Atendimento)
        .ThenInclude(a => a.GrupoArtigos)


    .Where(h => h.IdAtendimento == id)
    .OrderByDescending(h => h.DataAlteracao)
    .ToListAsync();

        }

    }
}