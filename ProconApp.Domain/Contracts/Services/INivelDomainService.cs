using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Setores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface INivelDomainService
    {
        Task<NivelResponseDto> Criar(NivelRequestDto resquest);
        Task<NivelRequestDto> ObterPorId(Guid IdSexo);

        // SexoResponseDto? SexoEmUso(string nomeSexo);
        Task<List<NivelResponseDto>> ConsultarNivel();
        Task<NivelRequestDto> Alterar(Guid id, NivelRequestDto request);
        // Novo método com ordenação
        Task<List<NivelResponseDto>> ConsultarNivelOrdem();
        Task<List<NivelResponseDto>> ConsultarNivelPorNome(string nomeSetor);
    }
}
