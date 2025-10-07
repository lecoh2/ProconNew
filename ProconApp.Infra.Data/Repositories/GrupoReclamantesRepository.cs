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
    public class GrupoReclamantesRepository : BaseRepository<GrupoReclamantes, Guid>, IGrupoReclamantesRepository
    {
        public GrupoReclamantesRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<GrupoReclamantes> GetByIdReclamantesIdReclamacao(Guid idReclamante, Guid idReclamacao)
        {
            return await _context.GrupoReclamantes
      .Where(gr => gr.IdReclamante == idReclamante && gr.IdReclamacao == idReclamacao)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamantes> ExistReclamanteReclamacaosAsync(Guid idReclamacao, Guid idReclamante)
        {
            return await _context.GrupoReclamantes
                .FirstOrDefaultAsync(gr => gr.IdReclamacao == idReclamacao && gr.IdReclamante == idReclamante);
        }

    }

}




