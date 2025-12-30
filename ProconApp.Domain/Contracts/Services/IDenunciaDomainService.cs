using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Setores;

using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IDenunciaDomainService
    {
    
        Task<DenunciaResponseDto> Criar(DenunciaRequestDto request);
        Task<List<DenunciaResponseDto>> ConsultarDenuncia();
        Task<DenunciaUpdateRequestDto> AlterarDenuncia(Guid id, DenunciaUpdateRequestDto request);
        Task<MemoryStream> ObterRelatorioDenuncia(int codigo, string anoBase);
        Task<DenunciaResponseDto> ConsultarPorId(Guid idDenuncia);
        Task<PagedResult<DenunciaResponseDto>> ConsultarDenunciaComPaginacao(
          int pageNumber,
          int pageSize,
          string? searchTerm = null); // adiciona searchTerm



    }
}
