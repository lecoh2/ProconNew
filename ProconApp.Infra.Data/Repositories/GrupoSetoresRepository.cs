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
    public class GrupoSetoresRepository : BaseRepository<GrupoSetores, Guid>, IGrupoSetoresRepository
    {
        public GrupoSetoresRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<GrupoSetores> ExistUsuarioSetorAsync(Guid idUsuario, Guid idSetor)
        {
            return await _context.GrupoSetores
                .FirstOrDefaultAsync(gr => gr.IdUsuario == idUsuario && gr.IdSetor == idSetor);
        }

        public async Task<GrupoSetores> GetByIdUSuarioIdSetor(Guid idUsuario, Guid idSetor)
        {
            return await _context.GrupoSetores

        .Where(gr => gr.IdUsuario == idUsuario && gr.IdSetor == idSetor)
        .FirstOrDefaultAsync();
        }

    }
}
