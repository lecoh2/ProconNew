using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoReclamantesRepository : IBaseRepository<GrupoReclamantes, Guid>
    {
        Task<GrupoReclamantes> GetByIdReclamantesIdReclamacao(Guid idReclamante, Guid IdReclamacao);
        Task<GrupoReclamantes> ExistReclamanteReclamacaosAsync(Guid idReclamacao, Guid idReclamante);
    }
}
