using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoReclamantesPJRepository : IBaseRepository<GrupoReclamantesPJ, Guid>
    {
        Task<GrupoReclamantesPJ> GetByIdReclamantesPJIdReclamacao(Guid idReclamante, Guid IdReclamacao);
        Task<GrupoReclamantesPJ> ExistReclamanteReclamacaosPJAsync(Guid idReclamacao, Guid idReclamante);
    }
}
