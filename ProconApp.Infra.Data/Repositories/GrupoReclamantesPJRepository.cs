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
    public class GrupoReclamantesPJRepository : BaseRepository<GrupoReclamantesPJ, Guid>, IGrupoReclamantesPJRepository
    {
        public GrupoReclamantesPJRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<GrupoReclamantesPJ> GetByIdReclamantesPJIdReclamacao(Guid idReclamante, Guid idReclamacao)
        {
            return await _context.GrupoReclamantesPJ
      .Where(gr => gr.IdReclamante == idReclamante && gr.IdReclamacao == idReclamacao)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamantesPJ> ExistReclamanteReclamacaosPJAsync(Guid idReclamacao, Guid idReclamante)
        {
            return await _context.GrupoReclamantesPJ
                .FirstOrDefaultAsync(gr => gr.IdReclamacao == idReclamacao && gr.IdReclamante == idReclamante);
        }

    }

}