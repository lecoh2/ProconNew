using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class TipoTriagemRepository : BaseRepository<TipoTriagem, Guid>, ITipoTriagemRepository
    {
        public TipoTriagemRepository(SqlServerContext context) : base(context)
        {
        }

        public TipoTriagem? TipoTriagemInUse(string nomeTipoTriagem)
        {
            return _context.Set<TipoTriagem>().FirstOrDefault(s => s.NomeTipoTriagem == nomeTipoTriagem);

        }
        public async Task<TipoTriagem?> GetByIdAsync(Guid? idTipoTriagem)
        {
            return await _context.Set<TipoTriagem>()
                                 .FirstOrDefaultAsync(e => e.IdTipoTriagem == idTipoTriagem);
        }
    }
}
