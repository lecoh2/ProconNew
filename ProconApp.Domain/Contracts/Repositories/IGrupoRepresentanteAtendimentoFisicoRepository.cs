using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoRepresentanteAtendimentoFisicoRepository : IBaseRepository<GrupoRepresentanteAtendimentoFisico, Guid>
    {
        Task<GrupoRepresentanteAtendimentoFisico> GetByIdGrupoRepresentanteIAtendimentoFisico(Guid idReclamante, Guid idAtendimento);
        Task<GrupoRepresentanteAtendimentoFisico> ExistGrupoRepresentanteFisicoAtendimentosAsync(Guid idAtendimento, Guid idReclamante);

    }
}
