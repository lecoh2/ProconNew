using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamantesDomainService
    {
        Task<bool> RemoverReclamantesAsync(Guid idReclamacao, Guid idReclamante);
        Task<bool> AdicionarReclamanteAsync(Guid idReclamacao, Guid idReclamante);
    }
}
