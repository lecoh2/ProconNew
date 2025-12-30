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
using ProconApp.Domain.Models.Dtos.Setores;


namespace ProconApp.Infra.Data.Repositories
{

    public class SetoresRepository : BaseRepository<Setor, Guid>, ISetoresRepository
    {
        private readonly SqlServerContext _context;

        public SetoresRepository(SqlServerContext context)
: base(context)
        {
            _context = context;
        }

        public Task<Setor> GetById(Guid idUsaurio)
        {
            throw new NotImplementedException();
        }

        public async Task<Setor>? GetByIdAsync(Guid idSetor)
        {
            //using (var dataContext = new DataContext())
            //{
            //    return dataContext.Set<Sexo>().Find(IdSexo);

            //    //var query = @"SELECT * FROM Sexo WHERE IdSexo = @IdSexo";
            //    //var result = connection.QueryFirstOrDefault<Sexo>(query, new { IdSexo = id });
            //}
            return await _context.Set<Setor>().FirstOrDefaultAsync(s => s.IdSetor == idSetor);

        }

        public async Task<List<Setor>> GetSetoresPorNomeAsync(string nomeSetor)
        {
        
            var query = _context.Setor
                .OfType<Setor>()                
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nomeSetor))
            {
                query = query.Where(p => p.NomeSetor.Contains(nomeSetor));
            }

            return await query.ToListAsync();
        }
        

        public Setor? SetoresInUse(string nomeSetor)
        {
            return _context.Set<Setor>().FirstOrDefault(s => s.NomeSetor == nomeSetor);
        }
    }
}
