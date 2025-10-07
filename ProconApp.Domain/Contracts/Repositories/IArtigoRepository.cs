using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IArtigoRepository : IBaseRepository<Artigo, Guid>     
    {
        Task<Artigo>? GetById(Guid idArtigo);
       Task<Artigo>? ArtigoInUse(string Titulo);
        //Acordos? NivelInUse(string nomeNivel);
    }
}
