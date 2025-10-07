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
    internal class ControleNotificacaoIntimacaoRepository : BaseRepository<ControleNotificacao, Guid>, IControleNotificacaoIntimacaoRepository
    {
        public ControleNotificacaoIntimacaoRepository(SqlServerContext context)
: base(context)
        {
        }

        public async Task<int> GetAnoAtualAsync(int anoAtual)
        {
            return await _context.ControleNotificaoIntimacao
                .CountAsync(cv => cv.AnoBase == anoAtual.ToString());
        }
        public async Task<int> GetUltimoCodigolAsync(int anoAtual)
        {
            return await _context.ControleNotificaoIntimacao
                .Where(cv => cv.AnoBase == anoAtual.ToString())
                .OrderByDescending(cv => cv.DataCadastro)
                .Select(cv => (int)cv.Codigo)
                .FirstOrDefaultAsync();
        }
        public async Task<ControleNotificacao> GetById(Guid idControleNotificacao)
        {
            return _context.Set<ControleNotificacao>().Find(idControleNotificacao);
        }

        
    }
}