using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoRepresentanteAtendimentoJuridicoRepository : IBaseRepository<GrupoRepresentanteAtendimentoJuridico, Guid>
    {
        Task<GrupoRepresentanteAtendimentoJuridico> GetByIdRepresentanteIAtendimentoJuridico(Guid idAtendimento, Guid idReclamada);
        Task<GrupoRepresentanteAtendimentoJuridico> ExistRepresentanteJuridicoAtendimentosAsync(Guid idAtendimento, Guid idReclamada);
    }

}

