using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoSetoresRepository : IBaseRepository<GrupoSetores, Guid>
    {
        Task<GrupoSetores> GetByIdUSuarioIdSetor(Guid idUsuario, Guid idSetor);
        Task<GrupoSetores> ExistUsuarioSetorAsync(Guid idUsuario, Guid idSetor);
    }
}
