using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class TriagemRepository : BaseRepository<Triagem, Guid>, ITriagemRepository
    {
        public TriagemRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<Triagem>? GetById(Guid idTriagem)
        {
            return _context.Set<Triagem>().Find(idTriagem);
        }

        public async Task<Triagem> GetTriagemComRelacionamentosIdAsync(Guid idTriagem)
        {
            var triagem = await _context.Set<Triagem>()
                .Include(t => t.Reclamante)
                .Include(t => t.Empresa)
                .Include(t => t.ControleTriagem)
                .Include(t => t.TipoTriagem)
                .FirstOrDefaultAsync(t => t.IdTriagem == idTriagem);
            return triagem;
        }

        public async Task<List<Triagem>> GetTriagemComRelacionamentosAsync()
        {
            return await _context.Set<Triagem>()
                .Include(t => t.Reclamante)
                .Include(t => t.Empresa)
                .Include(t => t.ControleTriagem)
                .Include(t => t.TipoTriagem)
                .OrderBy(t => t.ControleTriagem.Codigo)
                .ThenBy(t => t.ControleTriagem.AnoBase)
                .ToListAsync();
        }

        public async Task<Triagem> ObterRelatorioTriagem(int codigo, string anoBase)
        {
            return await _context.Set<Triagem>()
        .Include(t => t.Reclamante)
        .Include(t => t.Empresa)
        .Include(t => t.ControleTriagem)
        .Include(t => t.TipoTriagem)
        .FirstOrDefaultAsync(t => t.ControleTriagem.Codigo == codigo && t.ControleTriagem.AnoBase == anoBase);
        }
        public async Task<Triagem?> GetTriagemComControleAsync(Guid idTriagem)
        {
            return await _context.Triagem
                .Include(t => t.ControleTriagem)
                .FirstOrDefaultAsync(t => t.IdTriagem == idTriagem);
        }

    }
}
