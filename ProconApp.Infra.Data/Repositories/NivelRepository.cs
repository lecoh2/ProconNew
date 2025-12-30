using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    //public  class NivelRepository : BaseRepositoryanti<Nivel>, INivelRepository
    //{
    public class NivelRepository : BaseRepository<Niveis, Guid>, INivelRepository
    {
        public NivelRepository(SqlServerContext context)
: base(context)
        {
        }

        public Niveis? GetById(Guid idNivel)
        {
            //using (var dataContext = new DataContext())
            //{
            //    return dataContext.Set<Nivel>().Find(idNivel);

            //    //var query = @"SELECT * FROM Sexo WHERE IdSexo = @IdSexo";
            //    //var result = connection.QueryFirstOrDefault<Sexo>(query, new { IdSexo = id });
            //}
            return _context.Set<Niveis>().Find(idNivel);
        }
        public Niveis? NivelInUse(string nomeNivel)
        {
            //using (var dataContext = new DataContext())
            //{
            //    //var query = @"SELECT NomeSexo FROM SExo
            //    //            WHERE NOMESEXO = @NomeSexo";
            //    //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
            //    //{ NomeSexo = nomeSexo }).FirstOrDefault();
            //    return dataContext.Set<Nivel>().FirstOrDefault(s => s.NomeNivel == nomeNivel);
            //}
            return _context.Set<Niveis>().FirstOrDefault(s => s.NomeNivel == nomeNivel);
        }
        public async Task<List<Niveis>> GetNivelPorNomeAsync(string nomeNivel)
        {

            var query = _context.Niveis
                .OfType<Niveis>()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nomeNivel))
            {
                query = query.Where(p => p.NomeNivel.Contains(nomeNivel));
            }

            return await query.ToListAsync();
        }

        public async Task<Niveis> GetByIdSetor(Guid idNivel)
        {
            return _context.Set<Niveis>().Find(idNivel);
        }
    }
}