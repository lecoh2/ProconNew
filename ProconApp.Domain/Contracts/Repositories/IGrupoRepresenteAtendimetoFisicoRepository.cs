using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoRepresenteAtendimetoFisicoRepository : IBaseRepository<GrupoRepresentanteAtendimentoFisico, Guid>
    {
        Task<GrupoRepresentanteAtendimentoFisico> GetByIdRepresentanteIAtendimentoFisico(Guid idAtendimento, Guid idReclamante);
        Task<GrupoRepresentanteAtendimentoFisico> ExistRepresentanteFisicoAtendimentosAsync(Guid idAtendimento, Guid idReclamante);
    }

}

