using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface ILocaisRepository : IBaseRepository<Locais, Guid>
    {
        Task<Locais>? GetById(Guid idLocais); 

                Task<Locais>? LocaisInUse(string nomeLocalizacao);

    }
}
