using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamantesPJDomainService
    {
        Task<bool> RemoverReclamantesPJAsync(Guid idReclamacao, Guid idReclamante);
        Task<bool> AdicionarReclamantePJAsync(Guid idReclamacao, Guid idReclamante);
    }
}
