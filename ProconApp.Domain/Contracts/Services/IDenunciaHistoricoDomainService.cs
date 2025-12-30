using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IDenunciaHistoricoDomainService
    {
        Task<List<DenunciaHistoricoResponseDto>> ConsultarDenunciaHistorico(Guid idDenuncia);
    }
}
