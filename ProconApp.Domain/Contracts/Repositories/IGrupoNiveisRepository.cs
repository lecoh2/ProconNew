using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoNiveisRepository : IBaseRepository<GrupoNiveis, Guid>
    {
        Task<GrupoNiveis> GetByIdUsuarioIdNivel(Guid idUsuario, Guid idNivel);
        Task<GrupoNiveis> ExistUsuarioNivelAsync(Guid idUsuario, Guid idNivel);
    }
}
