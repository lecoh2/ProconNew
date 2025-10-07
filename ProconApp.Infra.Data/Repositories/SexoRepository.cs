using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Sexo;


namespace ProconApp.Infra.Data.Repositories
{

    public class SexoRepository : BaseRepository<Sexo, Guid>, ISexoRepository
    {
        private readonly SqlServerContext _context;

        public SexoRepository(SqlServerContext context)
: base(context)
        {
            _context = context;
        }



        public async Task<Sexo>? GetByIdAsync(Guid idSexo)
        {
            //using (var dataContext = new DataContext())
            //{
            //    return dataContext.Set<Sexo>().Find(IdSexo);

            //    //var query = @"SELECT * FROM Sexo WHERE IdSexo = @IdSexo";
            //    //var result = connection.QueryFirstOrDefault<Sexo>(query, new { IdSexo = id });
            //}
            return await _context.Set<Sexo>().FirstOrDefaultAsync(s => s.IdSexo == idSexo);

        }

        //public List<SexoResponseDto> GetSex()
        //{
        //    var sexos = _context.Set<Sexo>().ToList();
        //}

        public Sexo? SexInUse(string nomeSexo)
        {

            //using (var dataContext = new DataContext())
            //{
            //    //var query = @"SELECT NomeSexo FROM SExo
            //    //            WHERE NOMESEXO = @NomeSexo";
            //    //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
            //    //{ NomeSexo = nomeSexo }).FirstOrDefault();
            //    return dataContext.Set<Sexo>().FirstOrDefault(s => s.NomeSexo == nomeSexo);
            //}
            return _context.Set<Sexo>().FirstOrDefault(s => s.NomeSexo == nomeSexo);
        }
    }
}
