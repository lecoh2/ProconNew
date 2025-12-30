using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoArtigoDenunciaRepository : IBaseRepository<GrupoArtigosDenuncia, Guid>    {

        Task<GrupoArtigosDenuncia> GetByIdArtigoDenuncia(Guid idADenuncia, Guid idArtigo);
        Task<GrupoArtigosDenuncia> ExistArtigoDenunciaAsync(Guid idDenuncia, Guid idArtigo);
    }
}
