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
    public class ResultadoRepository : BaseRepository<Resultado, Guid>, IResultadoRepository
    {
        public ResultadoRepository(SqlServerContext context)
: base(context)
        {
        }

     
        public async Task<Resultado> GetById(Guid idResultado)
        {
            return _context.Set<Resultado>().Find(idResultado);
        }

        public async Task<Resultado> ResultadoInUse(string nomeResultado)
        {
            return _context.Set<Resultado>().FirstOrDefault(s => s.NomeResultado == nomeResultado);
        }
    }
}
