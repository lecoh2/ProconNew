using ProconApp.Domain.Models.Dtos.Atendimento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IAtendimentoHistoricoDomainService
    {
        Task<List<AtendimentoHistoricoResponseDto>> ConsultarAtendimentoHistorico(Guid id);
    }
}
