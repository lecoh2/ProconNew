using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface ISetoresRepository : IBaseRepository<Setor, Guid>
    {
        Task<Setor> GetById(Guid idUsuario);
        Setor? SetoresInUse(string nomeSexo);
        Task<List<Setor>> GetSetoresPorNomeAsync(string nome);
    }
}
