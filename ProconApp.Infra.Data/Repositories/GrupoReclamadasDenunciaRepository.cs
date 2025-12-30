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
    public class GrupoReclamadasDenunciaRepository : BaseRepository<GrupoReclamadasDenuncia, Guid>, IGrupoReclamadasDenunciaRepository
    {
        public GrupoReclamadasDenunciaRepository(SqlServerContext context) : base(context)
        {

        }

        public async Task<GrupoReclamadasDenuncia> GetByIdReclamadasIdDenuncia(Guid idReclamada, Guid idDenuncia)
        {
            return await _context.GrupoReclamadasDenuncia
      .Where(gr => gr.IdReclamada == idReclamada && gr.IdDenuncia == idDenuncia)
      .FirstOrDefaultAsync();
        }

        public async Task<GrupoReclamadasDenuncia> ExistReclamanteDenunciaAsync(Guid idDenuncia, Guid idReclamada)
        {
            return await _context.GrupoReclamadasDenuncia
                .FirstOrDefaultAsync(gr => gr.IdDenuncia == idDenuncia && gr.IdReclamada == idReclamada);
        }
    }
}