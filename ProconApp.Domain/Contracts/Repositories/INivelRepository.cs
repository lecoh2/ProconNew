using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface INivelRepository : IBaseRepository<Niveis, Guid>
    {
        Niveis? GetById(Guid IdNivel);
        Task<Niveis> GetByIdSetor(Guid idNivel);
        Niveis? NivelInUse(string nomeNivel);
        Task<List<Niveis>> GetNivelPorNomeAsync(string nome);

    }
}
