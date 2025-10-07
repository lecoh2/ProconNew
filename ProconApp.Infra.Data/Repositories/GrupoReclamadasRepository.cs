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
    public class GrupoReclamadasRepository : BaseRepository<GrupoReclamadas, Guid>, IGrupoReclamadasRepository
    {
        public GrupoReclamadasRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<bool> GetById(Guid idReclamacao, Guid idReclamada)
        {
            // Verifica se existe uma relação entre 'IdReclamacao' e 'IdReclamada'
            return await _context.Set<GrupoReclamadas>()
                .AnyAsync(gr => gr.IdReclamacao == idReclamacao && gr.IdReclamada == idReclamada);
        }

        public async Task<GrupoReclamadas> ExistReclamadaReclamacaosAsync(Guid idReclamacao, Guid idReclamada)
        {
            return await _context.GrupoReclamadas
                .FirstOrDefaultAsync(gr => gr.IdReclamacao == idReclamacao && gr.IdReclamada == idReclamada);
        }


        public async Task<GrupoReclamadas> GetByIdReclamadaIdReclamacao(Guid idReclamada, Guid idReclamacao)
        {
            return await _context.GrupoReclamadas
        
        .Where(gr => gr.IdReclamada == idReclamada && gr.IdReclamacao == idReclamacao)
        .FirstOrDefaultAsync();
        }

       
    }
}

