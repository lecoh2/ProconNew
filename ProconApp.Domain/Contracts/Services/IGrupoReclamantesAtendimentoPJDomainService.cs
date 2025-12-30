using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamantesAtendimentoPJDomainService
    {
        Task<bool> RemoverGrupoReclamantesAtendimentoPJAsync(Guid idReclamante, Guid idAtendimento);
        Task<bool> AdicionarGrupoReclamantesAtendimentoPJAsync(Guid idReclamante, Guid idAtendimento);
    }
}
