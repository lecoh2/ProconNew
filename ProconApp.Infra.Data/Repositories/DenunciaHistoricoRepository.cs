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
    public class DenunciaHistoricoRepository : BaseRepository<DenunciaHistorico, Guid>, IDenunciaHistoricoRepository
    {
        public DenunciaHistoricoRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<List<DenunciaHistorico>> GetDenunciaHistoricoComRelacionamentosAsync(Guid idTriagem)
        {
            return await _context.Set<DenunciaHistorico>()
                .Where(t => t.IdDenuncia == idTriagem)
                 .Include(t => t.Reclamante)
                 .Include(t => t.Empresa)            
                 .Include(t => t.Usuario)
                  .ThenInclude(u => u.Pessoa) // Inclui os dados da pessoa vinculada ao usuário

                 .Include(t => t.ControleDenuncia)

                 .OrderByDescending(t => t.DataAtualizacao)
                 .ToListAsync();
        }
    }
}
