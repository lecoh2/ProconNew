using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IPessoaHistoricoRepository : IBaseRepository<PessoaHistorico, Guid>
    {
        Task<List<PessoaHistorico>> GetPessoaFisicaHistoricoComRelacionamentosAsync(Guid id);
        Task<List<PessoaHistorico>> GetPessoaJuridicaHistoricoComRelacionamentosAsync(Guid id);
    }
}
