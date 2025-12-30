using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IFotosRepository : IBaseRepository<Fotos, Guid>
    {
        Task<Fotos> GetById(Guid idFoto);
        Task<Fotos?> GetFotoPorUsuarioAsync(Guid idUsuario);
    }
}
