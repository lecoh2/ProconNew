using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Dtos.Triagem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface ITriagemDomainService
    {
        Task<TriagemResponseDto> Criar(TriagemRequestDto request);
        Task<List<TriagemResponseDto>> ConsultarTriagem();
        Task<TriagemUpdateRequestDto> AlterarTriagem(Guid id, TriagemUpdateRequestDto request);
        Task<MemoryStream> ObterRelatorioTriagem(int codigo, string anoBase);
        Task<TriagemResponseDto> ConsultarPorId(Guid idTriagem);

    }
}
