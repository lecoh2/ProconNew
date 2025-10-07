using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoReclamanteRepository : IBaseRepository<GrupoReclamantes, Guid>
    {
        // Task<bool> GetById(Guid IdReclamacao, Guid IdReclamada);
        Task<GrupoReclamantes> GetByIdReclamanteIdReclamacao(Guid id);
        Task<GrupoReclamantes> ExistReclamanteReclamacaosAsync(Guid idReclamacao, Guid idReclamante);

    }
}

