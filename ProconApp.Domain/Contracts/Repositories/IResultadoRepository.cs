using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IResultadoRepository : IBaseRepository<Resultado, Guid>
    {
        Task<Resultado> GetById(Guid IdResultado);
        Task<Resultado> ResultadoInUse(string nomeResultado);
    }
}
