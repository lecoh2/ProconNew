using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamantesAtendimentoDomainsService
    {
        Task<bool> RemoverReclamantesAtendimentoAsync(Guid idAtendimento, Guid idReclamante);
        Task<bool> AdicionarReclamanteAtendimentoAsync(Guid idAtendimento, Guid idReclamante);
    }




}
