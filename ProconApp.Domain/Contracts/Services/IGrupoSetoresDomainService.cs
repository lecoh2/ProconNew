using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoSetoresDomainService
    {
        Task<bool> RemoverSetorAsync(Guid idUsuario, Guid idSetor);
        Task<bool> AdicionarSetorAsync(Guid idUsuario, Guid idSetor);
    }
}
