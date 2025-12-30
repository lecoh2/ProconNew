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
    public class GrupoNiveisRepository : BaseRepository<GrupoNiveis, Guid>, IGrupoNiveisRepository
    {
        public GrupoNiveisRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<GrupoNiveis> ExistUsuarioNivelAsync(Guid idUsuario, Guid idNivel)
        {
            return await _context.GrupoNiveis
               .FirstOrDefaultAsync(gr => gr.IdUsuario == idUsuario && gr.IdNivel == idNivel);
        }

        public async Task<GrupoNiveis> GetByIdUsuarioIdNivel(Guid idUsuario, Guid idNivel)
        {
            return await _context.GrupoNiveis

        .Where(gr => gr.IdUsuario == idUsuario && gr.IdNivel == idNivel)
        .FirstOrDefaultAsync();
        }

       
    }
}
