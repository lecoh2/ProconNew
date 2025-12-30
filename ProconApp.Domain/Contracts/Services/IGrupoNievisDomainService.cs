using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoNiveisDomainService
    {
        Task<bool> RemoverNivelAsync(Guid idUsuario, Guid idNivel);
        Task<bool> AdicionarNivelAsync(Guid idUsuario, Guid idNivel);
    }
}
