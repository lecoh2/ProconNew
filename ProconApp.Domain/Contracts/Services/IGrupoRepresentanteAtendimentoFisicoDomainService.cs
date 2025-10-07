using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoRepresentanteAtendimentoFisicoDomainService
    {
        Task<bool> RemoverRepresentanteReclamantesFisicoAsync(Guid idAtendimento, Guid idReclamada);
        Task<bool> AdicionarRepresentanteAtendimentoFisicoAsync(Guid idAtendimento, Guid idReclamada);
    }
}
