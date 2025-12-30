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
    public class FailedLoginAttemptRepository : BaseRepository<FailedLoginAttempt, Guid>, IFailedLoginAttemptRepository
    {
        public FailedLoginAttemptRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task AddAsync(FailedLoginAttempt entity)
        {
            await _context.Set<FailedLoginAttempt>().AddAsync(entity);
        }

        public async Task<int> CountRecentFailedAttemptsByUserAsync(Guid idUsuario)
        {
            return await _context.Set<FailedLoginAttempt>()
                .Where(f => f.IdUsuario == idUsuario)
                .CountAsync();
        }

        public async Task<int> CountFailedAttemptsByLoginAsync(string login)
        {
            return await _context.Set<FailedLoginAttempt>()
                .Where(f => f.Login == login)
                .CountAsync();
        }

        public async Task ClearFailedAttemptsForUserAsync(Guid idUsuario)
        {
            var list = _context.Set<FailedLoginAttempt>().Where(f => f.IdUsuario == idUsuario);
            _context.Set<FailedLoginAttempt>().RemoveRange(list);
            await Task.CompletedTask;
        }
    }

}
