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
            Niveis? NivelInUse(string nomeNivel);
      
    }
}
