using ProconApp.Domain.Models.Dtos.Resultado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IResultadoDomainService
    {
        Task<ResultadoResponseDto> Criar(ResultadoRequestDto resquest);
        Task<ResultadoRequestDto> ObterPorId(Guid IdSexo);

        // SexoResponseDto? SexoEmUso(string nomeSexo);
        Task<List<ResultadoResponseDto>> ConsultarResultado();
      //  Task<ResultadoRequestDto> Alterar(Guid id, ResultadoRequestDto request);
        // Novo método com ordenação
        Task<List<ResultadoResponseDto>> ConsultarResultadoOrdem();
    }
}
