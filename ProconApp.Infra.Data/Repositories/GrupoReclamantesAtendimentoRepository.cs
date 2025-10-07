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
    public class GrupoReclamantesAtendimentoRepository : BaseRepository<GrupoReclamantesAtendimento, Guid>, IGrupoReclamantesAtendimentoRepository
    {
        public GrupoReclamantesAtendimentoRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<GrupoReclamantesAtendimento> GetByIdGrupoReclamantesIAtendimento(Guid idReclamante, Guid idAtendimento)
        {
            return await _context.GrupoReclamantesAtendimento
      .Where(gr => gr.IdReclamante == idReclamante && gr.IdAtendimento == idAtendimento)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamantesAtendimento> ExistGrupoReclamanteAtendimentoAsync(Guid idAtendimento, Guid idReclamante)
        {
            return await _context.GrupoReclamantesAtendimento
                .FirstOrDefaultAsync(gr => gr.IdAtendimento == idAtendimento && gr.IdReclamante == idReclamante);
        }

      
    }
}

