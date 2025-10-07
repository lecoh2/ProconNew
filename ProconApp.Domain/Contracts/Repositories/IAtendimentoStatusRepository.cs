using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IAtendimentoStatusRepository : IBaseRepository<AtendimentoStatus, Guid>
    {
        Task<AtendimentoStatus>? GetById(Guid idAtendimentoStatus);
        Task<AtendimentoStatus>? AtendimentoStatusInUse(string nomeStatus);
    }
}
