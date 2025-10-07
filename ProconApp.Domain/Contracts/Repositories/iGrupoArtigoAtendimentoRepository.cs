using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoArtigoAtendimentoRepository : IBaseRepository<GrupoArtigosAtendimento, Guid>
    {

        Task<GrupoArtigosAtendimento> GetByIdArtigoAtendimento(Guid idAtendimento, Guid idAtrigo);
        Task<GrupoArtigosAtendimento> ExistArtigoAtendimentoAsync(Guid idAtendimento, Guid idArtigo);
    }
}
