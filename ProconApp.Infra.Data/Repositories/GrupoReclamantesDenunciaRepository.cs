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
    public class GrupoReclamantesDenunciaRepository : BaseRepository<GrupoReclamantesDenuncia, Guid>, IGrupoReclamantesDenunciaRepository
    {
        public GrupoReclamantesDenunciaRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<GrupoReclamantesDenuncia> GetByIdGrupoReclamantesIdDenuncia(Guid idReclamante, Guid idDenuncia)
        {
            return await _context.GrupoReclamantesDenuncia
      .Where(gr => gr.IdReclamante == idReclamante && gr.IdDenuncia == idDenuncia)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamantesDenuncia> ExistGrupoReclamanteDenunciaAsync(Guid idDenuncia, Guid idReclamante)
        {
            return await _context.GrupoReclamantesDenuncia
                .FirstOrDefaultAsync(gr => gr.IdDenuncia == idDenuncia && gr.IdReclamante == idReclamante);
        }


    }
}