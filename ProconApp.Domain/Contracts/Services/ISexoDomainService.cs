using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface ISexoDomainService
    {
        Task<SexoResponseDto> Criar(SexoRequestDto resquest);
        Task<SexoRequestDto> ObterPorId(Guid IdSexo);

        // SexoResponseDto? SexoEmUso(string nomeSexo);
        Task<List<SexoResponseDto>> ConsultarSexo();
        Task<SexoRequestDto> Alterar(Guid id, SexoRequestDto request);

    }
}
