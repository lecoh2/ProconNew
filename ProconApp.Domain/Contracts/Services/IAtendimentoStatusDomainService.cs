using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.AtendimentoStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IAtendimentoStatusDomainService
    {
        Task<AtendimentoStatusResponseDto> Criar(AtendimentoStatusRequestDto resquest);
        Task<List<AtendimentoStatusResponseDto>> ConsultarAcordoOrdem();
        Task<AtendimentoStatusRequestDto> Alterar(Guid id, AtendimentoStatusRequestDto request);
    }
}
