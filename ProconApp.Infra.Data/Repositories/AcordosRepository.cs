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
    public class AcordosRepository : BaseRepository<Acordos, Guid>, IAcordosRepository
    {
        public AcordosRepository(SqlServerContext context): base(context)
        {
        }

        public async Task<Acordos?> AcordoInUse(string nomeAcordo)
        {
            return await _context.Set<Acordos>()
                .FirstOrDefaultAsync(s => s.NomeAcordo == nomeAcordo);
        }


        public async Task<Acordos?> GetById(Guid idAcordo)
        {
            return await _context.Set<Acordos>()
                .OrderBy(a => a.NomeAcordo)
                .FirstOrDefaultAsync(a => a.IdAcordo == idAcordo);
        }

    }
}
