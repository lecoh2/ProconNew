using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Dtos.TipoTriagem;

namespace ProconApp.Domain.Contracts.Services
{
    public interface ITipoTriagemDomainService
    {
        Task<TipoTriagemResponseDto> Criar(TipoTriagemRequestDto resquest);
        Task<List<TipoTriagemResponseDto>> ConsultarTipoTriagem();
        Task<TipoTriagemRequestDto> Alterar(Guid id, TipoTriagemRequestDto request);
        Task<bool> ExcluirTipoTriagemAsync(Guid id);
        Task<TipoTriagemResponseDto> ConsultarPorId(Guid idTipoTriagem);
    }
}
