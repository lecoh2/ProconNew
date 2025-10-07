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
    public class GrupoReclamadasAtendimentoRepository : BaseRepository<GrupoReclamadasAtendimento, Guid>, IGrupoReclamandasAtendimentoRepository
    {
        public GrupoReclamadasAtendimentoRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<GrupoReclamadasAtendimento> GetByIdReclamadasIAtendimento(Guid idReclamada, Guid idAtendimento)
        {
            return await _context.GrupoReclamadasAtendimento
      .Where(gr => gr.IdReclamada == idReclamada && gr.IdAtendimento == idAtendimento)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamadasAtendimento> ExistReclamanteAtendimentoAsync(Guid idAtendimento, Guid idReclamada)
        {
            return await _context.GrupoReclamadasAtendimento
                .FirstOrDefaultAsync(gr => gr.IdAtendimento == idAtendimento && gr.IdReclamada == idReclamada);
        }

     
    }
}
