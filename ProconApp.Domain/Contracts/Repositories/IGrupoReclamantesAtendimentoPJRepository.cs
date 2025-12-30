using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoReclamantesAtendimentoPJRepository : IBaseRepository<GrupoReclamantesAtendimentoPJ, Guid>
    {
        Task<GrupoReclamantesAtendimentoPJ> GetByIdGrupoReclamantesIAtendimentoPJ(Guid idAtendimento, Guid IdReclamante);

    }
}

