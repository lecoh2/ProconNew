using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoReclamantesAtendimentoRepository : IBaseRepository<GrupoReclamantesAtendimento, Guid>
    {
        Task<GrupoReclamantesAtendimento> GetByIdGrupoReclamantesIAtendimento(Guid idAtendimento, Guid IdReclamante);

    }
}
    

