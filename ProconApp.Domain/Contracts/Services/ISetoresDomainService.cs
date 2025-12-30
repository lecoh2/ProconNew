using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProconApp.Domain.Contracts.Services
{
    public interface ISetoresDomainService
    {
        Task<SetoresResponseDto> Criar(SetoresRequestDto resquest);
        Task<SetoresRequestDto> ObterPorId(Guid IdSexo);

        // SexoResponseDto? SexoEmUso(string nomeSexo);
        Task<List<SetoresResponseDto>> ConsultarSetores();
        Task<SetoresRequestDto> Alterar(Guid id, SetoresRequestDto request);
        Task<List<SetoresResponseDto>> ConsultarSetoresOrdem();
        Task<List<SetoresResponseDto>> ConsultarSetoresPorNome(string nomeSetor);

    }
}
