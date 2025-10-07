using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class ArtigoRepository : BaseRepository<Artigo, Guid>, IArtigoRepository
    {
        public ArtigoRepository(SqlServerContext context): base(context)
        {
        }

        public async Task<Artigo>? ArtigoInUse(string titulo)
        {
            return _context.Set<Artigo>().FirstOrDefault(s => s.Titulo == titulo);
        }

        public async Task<Artigo?> GetById(Guid idArtigo)
        {
            return await _context.Set<Artigo>()
                .OrderBy(a => a.Titulo)
                .FirstOrDefaultAsync(a => a.IdArtigo == idArtigo);
        }

    }
}
