using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamantesDenunciaDomainService
    {
        Task<bool> RemoverGrupoReclamantesDenunciaAsync(Guid idReclamante, Guid idDenuncia);
        Task<bool> AdicionarGrupoReclamantesDenunciaAsync(Guid idReclamante, Guid idDenuncia);
    }
}
