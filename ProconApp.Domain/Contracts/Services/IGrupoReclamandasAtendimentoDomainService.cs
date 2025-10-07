using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamandasAtendimentoDomainService
    {
        Task<bool> RemoverReclamadaAtendimentoAsync(Guid idReclamada, Guid idAtendimento);
        Task<bool> AdicionarReclamadaAtendimentoAsync(Guid idAtendimento, Guid idReclamada);
    }
}
