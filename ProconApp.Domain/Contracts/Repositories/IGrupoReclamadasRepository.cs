using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IGrupoReclamadasRepository : IBaseRepository<GrupoReclamadas, Guid>
    {
       // Task<bool> GetById(Guid IdReclamacao, Guid IdReclamada);
        Task<GrupoReclamadas> GetByIdReclamadaIdReclamacao(Guid idReclamada, Guid IdReclamacao);
        Task<GrupoReclamadas> ExistReclamadaReclamacaosAsync(Guid idReclamacao, Guid idReclamada);

    }
}
