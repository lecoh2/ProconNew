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
    public class GrupoReclamantesAtendimentoPJRepository : BaseRepository<GrupoReclamantesAtendimentoPJ, Guid>, IGrupoReclamantesAtendimentoPJRepository
    {
        public GrupoReclamantesAtendimentoPJRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<GrupoReclamantesAtendimentoPJ> GetByIdGrupoReclamantesIAtendimentoPJ(Guid idReclamante, Guid idAtendimento)
        {
            return await _context.GrupoReclamantesAtendimentoPJ
      .Where(gr => gr.IdReclamante == idReclamante && gr.IdAtendimento == idAtendimento)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamantesAtendimentoPJ> ExistGrupoReclamanteAtendimentoPJAsync(Guid idAtendimento, Guid idReclamante)
        {
            return await _context.GrupoReclamantesAtendimentoPJ
                .FirstOrDefaultAsync(gr => gr.IdAtendimento == idAtendimento && gr.IdReclamante == idReclamante);
        }


    }
}