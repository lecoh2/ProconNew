using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using ProconApp.Infra.Data.Repositories;

namespace ProconApp.Infra.Data.Repositories
{
    public class GrupoRepresentanteAtendimentoJuridicoRepository : BaseRepository<GrupoRepresentanteAtendimentoJuridico, Guid>,
      IGrupoRepresentanteAtendimentoJuridicoRepository
    {


        public GrupoRepresentanteAtendimentoJuridicoRepository(SqlServerContext context) : base(context)
        {

        }

        public async Task<GrupoRepresentanteAtendimentoJuridico> ExistRepresentanteJuridicoAtendimentosAsync(Guid idAtendimento, Guid idReclamada)
        {
            return await _context.GrupoRepresentanteAtendimentoJuridico
                .FirstOrDefaultAsync(gr => gr.IdAtendimento == idAtendimento && gr.IdReclamada == idReclamada);
        }

        public async Task<GrupoRepresentanteAtendimentoJuridico> GetByIdRepresentanteIAtendimentoJuridico(Guid idReclamada, Guid idAtendimento)
        {
            return await _context.GrupoRepresentanteAtendimentoJuridico
.Where(gr => gr.IdReclamada == idReclamada && gr.IdAtendimento == idAtendimento)
.FirstOrDefaultAsync();
        }
    }
}
