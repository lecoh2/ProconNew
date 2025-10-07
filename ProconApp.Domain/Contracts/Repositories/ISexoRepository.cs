using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface  ISexoRepository : IBaseRepository<Sexo, Guid>
    {
       
       // Task<Sexo>? GetByIdAsync(Guid idSexo);
        Sexo? SexInUse(string nomeSexo);
        
    }
}
