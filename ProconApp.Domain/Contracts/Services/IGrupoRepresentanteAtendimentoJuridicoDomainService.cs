using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IGrupoRepresentanteAtendimentoJuridicoDomainService
    {
        Task<bool> RemoverGrupoRepresentanteReclamantesJuridicoAsync(Guid idReclamada, Guid idAtendimento);
        Task<bool> AdicionarGrupoRepresentanteAtendimentoJuridicoAsync(Guid idAtendimento, Guid idReclamada);
    }
}
