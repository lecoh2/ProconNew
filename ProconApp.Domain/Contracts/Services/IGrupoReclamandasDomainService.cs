using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamandasDomainService
    {
        Task<bool> RemoverReclamadaAsync(Guid idReclamada, Guid idReclamacao);
        Task<bool> AdicionarReclamadaAsync(Guid idReclamacao, Guid idReclamada);

    }
}
