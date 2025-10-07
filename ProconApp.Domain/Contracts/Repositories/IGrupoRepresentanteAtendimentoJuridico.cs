using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoRepresentanteAtendimentoJuridico : IBaseRepository<GrupoRepresentanteAtendimentoJuridico, Guid>
    {
        Task<GrupoRepresentanteAtendimentoJuridico> GetByIdRepresentanteJuridicoAtendimentoId(Guid idReclamante, Guid idAtendimento);
        Task<GrupoRepresentanteAtendimentoJuridico> ExistRepresentanteJuridicoAtendimentosAsync(Guid idReclamante, Guid idAtendimento);
    }
}
