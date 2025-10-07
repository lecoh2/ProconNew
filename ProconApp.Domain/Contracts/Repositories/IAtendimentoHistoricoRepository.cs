using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IAtendimentoHistoricoRepository : IBaseRepository<AtendimentoHistorico, Guid>
    {
        Task<List<AtendimentoHistorico>> GetAtendimentoHistoricoComRelacionamentosAsync(Guid id);
    }
}
