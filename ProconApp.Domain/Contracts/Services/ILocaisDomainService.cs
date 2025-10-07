using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Locais;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface ILocaisDomainService
    {
        Task<LocaisResponseDto> Criar(LocaisRequestDto resquest);
        Task<List<LocaisResponseDto>> ConsultarLocaisOrdem();
        Task<LocaisRequestDto> Alterar(Guid id, LocaisRequestDto request);
    }
}
