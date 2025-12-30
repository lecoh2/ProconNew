using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IFailedLoginAttemptRepository
    {
        Task AddAsync(FailedLoginAttempt entity);
        Task<int> CountRecentFailedAttemptsByUserAsync(Guid idUsuario);
        Task<int> CountFailedAttemptsByLoginAsync(string login);
        Task ClearFailedAttemptsForUserAsync(Guid idUsuario);
    }
}
