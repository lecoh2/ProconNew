using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoReclamadasDenunciaDomainService
    {
        Task<bool> RemoverReclamadaDenunciaAsync(Guid idReclamada, Guid idDenuncia);
        Task<bool> AdicionarReclamadaDenunciaAsync(Guid idDenuncia, Guid idReclamada);
    }
}
