using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Nivel;


namespace ProconApp.Domain.Contracts.Services
{
    public interface IAcordoDomainService
    {
        Task<AcordosResponseDto> Criar(AcordosRequestDto resquest);
        Task<List<AcordosResponseDto>> ConsultarAcordoOrdem();
        Task<AcordosRequestDto> Alterar(Guid id, AcordosRequestDto request);
    }
}
