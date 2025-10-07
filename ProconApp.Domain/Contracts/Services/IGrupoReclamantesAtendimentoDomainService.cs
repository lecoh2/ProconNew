using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamantesAtendimentoDomainService
    {
        Task<bool> RemoverGrupoReclamantesAtendimentoAsync(Guid idReclamante, Guid idAtendimento);
        Task<bool> AdicionarGrupoReclamantesAtendimentoAsync(Guid idReclamante, Guid idAtendimento);
    }
}
