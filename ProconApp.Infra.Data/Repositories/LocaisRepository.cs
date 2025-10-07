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
    public class LocaisRepository : BaseRepository<Locais, Guid>, ILocaisRepository
    {
        public LocaisRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<Locais?> LocaisInUse(string nomeLocais)
        {
            return await _context.Set<Locais>()
                .FirstOrDefaultAsync(s => s.NomeLocalizacao == nomeLocais);
        }
        public async Task<Locais>? GetById(Guid idLocais)
        {
            return _context.Set<Locais>().Find(idLocais);
        }
    }
}
