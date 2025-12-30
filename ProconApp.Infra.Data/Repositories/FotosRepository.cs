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
    public class FotosRepository : BaseRepository<Fotos, Guid>, IFotosRepository
    {
        public FotosRepository(SqlServerContext context) : base(context)
        {

        }

        public async Task<Fotos> GetById(Guid idFoto)
        {
            return await _context.Set<Fotos>()
               .FirstOrDefaultAsync(f => f.IdFoto == idFoto);
        }
        public async Task<Fotos?> GetFotoPorUsuarioAsync(Guid idUsuario)
        {
            return await _context.Set<Fotos>()
               .FirstOrDefaultAsync(f => f.IdUsuario == idUsuario);
        }

    }
}
