using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IPaAdminHistoricoDomainService
    {
        Task<List<PaAdminHistoricoResponseDto>> ConsultarPaAdminHistorico(Guid id);
    }
}
