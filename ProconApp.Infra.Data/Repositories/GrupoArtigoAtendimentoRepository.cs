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
    public class GrupoArtigoAtendimentoRepository : BaseRepository<GrupoArtigosAtendimento, Guid>, IGrupoArtigoAtendimentoRepository
    {
        public GrupoArtigoAtendimentoRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<bool> GetByIdArtigoIAtendimento(Guid IdArtigo)
        {
            // Verifica se existe uma relação entre 'IdReclamacao' e 'IdReclamada'
            return await _context.Set<GrupoArtigosAtendimento>()
                .AnyAsync(gr => gr.IdArtigo == IdArtigo);
        }

        public async Task<GrupoArtigosAtendimento> ExistArtigoAtendimentoAsync(Guid idAtendimento, Guid idArtigo)
        {
            return await _context.GrupoArtigosAtendimento
   .FirstOrDefaultAsync(gr => gr.IdAtendimento == idAtendimento && gr.IdArtigo == idArtigo);
        }

        public async Task<GrupoArtigosAtendimento> GetByIdArtigoAtendimento(Guid idArtigo, Guid idAtendimento)
        {
            return await _context.GrupoArtigosAtendimento
 .Where(gr => gr.IdAtendimento == idAtendimento && gr.IdArtigo == idArtigo)
 .FirstOrDefaultAsync();
        }

        
    }
}
