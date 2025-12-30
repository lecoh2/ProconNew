using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoArtigoDenunciaDomainService
    {
        Task<bool> RemoverArtigoDenunciaAsync(Guid idDenuncia, Guid idArtigo);
        Task<bool> AdicionarArtigoDenunciaAsync(Guid idDenuncia, Guid idArtigo);
    }
}
