using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class GrupoRepresententeAtendimentoFisicoRepository : BaseRepository<GrupoRepresentanteAtendimentoFisico, Guid>, IGrupoRepresentanteAtendimentoFisicoRepository
    {
        public GrupoRepresententeAtendimentoFisicoRepository(SqlServerContext context) : base(context)
        {

        }

        public async Task<GrupoRepresentanteAtendimentoFisico> ExistGrupoRepresentanteFisicoAtendimentosAsync(Guid idAtendimento, Guid idReclamante)
        {
            return await _context.GrupoRepresentanteAtendimentoFisico
    .FirstOrDefaultAsync(gr => gr.IdAtendimento == idAtendimento && gr.IdReclamante == idReclamante);
        }

        public async Task<GrupoRepresentanteAtendimentoFisico> GetByIdGrupoRepresentanteIAtendimentoFisico(Guid idReclamante, Guid idAtendimento)
        {
            return await _context.GrupoRepresentanteAtendimentoFisico
.Where(gr => gr.IdReclamante == idReclamante && gr.IdAtendimento == idAtendimento)
.FirstOrDefaultAsync();
        }
    }
}
