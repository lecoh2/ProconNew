using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IReclamacaoHistoricoRepository : IBaseRepository<ReclamacaoHistorico, Guid>
    {
        Task<List<ReclamacaoHistorico>> GetReclamacaoHistoricoComRelacionamentosAsync(Guid id);
    }
}
