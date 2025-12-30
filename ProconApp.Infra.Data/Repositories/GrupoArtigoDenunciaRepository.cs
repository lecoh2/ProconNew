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
    public class GrupoArtigoDenunciaRepository : BaseRepository<GrupoArtigosDenuncia, Guid>, IGrupoArtigoDenunciaRepository
    {
        public GrupoArtigoDenunciaRepository(SqlServerContext context) : base(context)
        {

        }
        public async Task<bool> GetByIdArtigoIdDenuncia(Guid idDenuncia)
        {
            // Verifica se existe uma relação entre 'IdReclamacao' e 'IdReclamada'
            return await _context.Set<GrupoArtigosDenuncia>()
                .AnyAsync(gr => gr.IdDenuncia == idDenuncia);
        }

        public async Task<GrupoArtigosDenuncia> ExistArtigoDenunciaAsync(Guid idDenuncia, Guid idArtigo)
        {
            return await _context.GrupoArtigosDenuncia
   .FirstOrDefaultAsync(gr => gr.IdDenuncia == idDenuncia && gr.IdArtigo == idArtigo);
        }

        public async Task<GrupoArtigosDenuncia> GetByIdArtigoDenuncia(Guid idArtigo, Guid idDenuncia)
        {
            return await _context.GrupoArtigosDenuncia
 .Where(gr => gr.IdDenuncia == idDenuncia && gr.IdArtigo == idArtigo)
 .FirstOrDefaultAsync();
        }

    }
}

