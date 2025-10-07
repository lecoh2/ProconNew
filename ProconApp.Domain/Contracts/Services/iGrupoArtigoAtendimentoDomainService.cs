using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoArtigoAtendimentoDomainService
    {
         
        Task<bool> RemoverArtigoAtendiemntoAsync(Guid idAtendimento, Guid idArtigo);
        Task<bool> AdicionarArtigoAtendimentoAsync(Guid idAtendimento, Guid idArtigo);
    }
}
