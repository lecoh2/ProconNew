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
    public class PaAdminHistoricoRepository : BaseRepository<PaAdminHistorico, Guid>, IPaAdminHistoricoRepository
    {
        public PaAdminHistoricoRepository(SqlServerContext context)
: base(context)
        {

        }

        public async Task<List<PaAdminHistorico>> GetPaAdminHistoricoComRelacionamentosAsync(Guid id)
        {
            return await _context.Set<PaAdminHistorico>()
                .Include(h => h.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(h => h.Reclamacao)
                    .ThenInclude(r => r.ControleReclamacao)
                .Include(h => h.Reclamacao)
                .Include(h => h.Locais) // <-- Adicionando os Locais aqui
                .Where(h => h.IdPa == id)
                .OrderByDescending(h => h.DataAlteracao)
                .ToListAsync();
        }




    }
}