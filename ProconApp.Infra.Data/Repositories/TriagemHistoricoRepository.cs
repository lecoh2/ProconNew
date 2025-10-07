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
    public class TriagemHistoricoRepository : BaseRepository<TriagemHistorico, Guid>, ITriagemHistoricoRepository
    {
        public TriagemHistoricoRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<List<TriagemHistorico>> GetTriagemHistoricoComRelacionamentosAsync(Guid idTriagem)
        {
            return await _context.Set<TriagemHistorico>()
                .Where(t => t.IdTriagem == idTriagem)
                 .Include(t => t.Reclamante)
                 .Include(t => t.Empresa)            
                 .Include(t => t.Usuario)
                  .ThenInclude(u => u.Pessoa) // Inclui os dados da pessoa vinculada ao usuário
                 .Include(t => t.TipoTriagem)
                 .Include(t => t.ControleTriagem)
                 .Include(t => t.Triagem)
                 .OrderByDescending(t => t.DataAtualizacao)
                 .ToListAsync();
        }
    }
}
