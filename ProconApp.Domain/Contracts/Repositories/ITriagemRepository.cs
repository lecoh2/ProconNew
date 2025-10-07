using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface ITriagemRepository : IBaseRepository<Triagem, Guid>
    {
        Task<Triagem> GetTriagemComRelacionamentosIdAsync(Guid idTriagem);
        Task<List<Triagem>> GetTriagemComRelacionamentosAsync();
      
        Task<Triagem> GetById(Guid idTriagem);
        Task<Triagem> ObterRelatorioTriagem(int codigo, string anoBase);
        Task<Triagem?> GetTriagemComControleAsync(Guid idTriagem);
    }
}
