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
    public class NotificacaoIntimacaoHistoricoRepository : BaseRepository<NotificacaoIntimacaoHistorico, Guid>, INotificacaoIntimacaoHistoricoRepository
    {
        public NotificacaoIntimacaoHistoricoRepository(SqlServerContext context)
: base(context)
        {
        }

        public async Task<List<NotificacaoIntimacaoHistorico>> GetNotificacaoIntimacaoHistoricoComRelacionamentosAsync(Guid id)
        {
            return await _context.Set<NotificacaoIntimacaoHistorico>()
                .Include(h => h.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(h => h.Reclamacao)
                    .ThenInclude(r => r.ControleReclamacao)
                .Include(h => h.Reclamacao)
                .Include(h => h.ControleNotificacao) // <-- Adicionando os Locais aqui
                .Where(h => h.IdNotificacao == id)
                .OrderByDescending(h => h.DataAlteracao)
                .ToListAsync();
        }
    }
}
