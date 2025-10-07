using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IControleAtendimentoRepository : IBaseRepository<ControleAtendimento, Guid>
    {
        Task<int> GetAnoAtualAsync(int anoAtual);
        Task<int> GetUltimoCodigolAsync(int anoAtual);
    }
}
