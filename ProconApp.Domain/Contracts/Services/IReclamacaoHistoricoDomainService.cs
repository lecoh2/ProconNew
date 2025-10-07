using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IReclamacaoHistoricoDomainService
    {
        Task<List<ReclamacaoHistoricoResponseDto>> ConsultarReclamacaoHistorico(Guid id);
    }
}
