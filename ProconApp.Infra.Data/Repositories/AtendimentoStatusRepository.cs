using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    public class AtendimentoStatusRepository : BaseRepository<AtendimentoStatus, Guid>, IAtendimentoStatusRepository
    {
        public AtendimentoStatusRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<AtendimentoStatus?> AtendimentoStatusInUse(string nomeStatus)
        {
            return await _context.Set<AtendimentoStatus>()
                .FirstOrDefaultAsync(s => s.NomeStatus == nomeStatus);
        }


        public async Task<AtendimentoStatus?> GetById(Guid idAtendimentoStatus)
        {
            return await _context.Set<AtendimentoStatus>()
                .OrderBy(a => a.NomeStatus)
                .FirstOrDefaultAsync(a => a.IdAtendimentoStatus == idAtendimentoStatus);
        }

    }
}