using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IAtaAudienciaHistoricoDomainService
    {
        Task<List<AtaAudienciaHistoricoResponseDto>> ConsultarAtaAudienciaHistorico(Guid id);
    }
}
