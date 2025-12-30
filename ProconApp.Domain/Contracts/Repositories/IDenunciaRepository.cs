using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IDenunciaRepository : IBaseRepository<Denuncia, Guid>
    {
        Task<Denuncia> GetByIdControleDenuncia(Guid idDenuncia);
        Task<List<DenunciaResponseDto>> GetDenunciaCompletaAsync();
        Task<Denuncia> GetDenunciaComRelacionamentosIdAsync(Guid idTriagem);
        Task<List<Denuncia>> GetDenunciaComRelacionamentosAsync();

        Task<List<DenunciaResponseDto>> GetDenunciaCompletaByIdAsync(Guid id);
        Task<Denuncia> ObterRelatorioDenuncia(int codigo, string anoBase);
        Task<Denuncia?> GetDenunciaComControleAsync(Guid idTriagem);
        Task<DenunciaResponseDto> GetDenunciaComGrupoReclamantesAsync(Guid idDenuncia);
        Task<Denuncia> ObterRelatorioDenunciaUpdate(Guid idDenuncia);
        Task<(int? Codigo, string? AnoBase)> ObterCodigoEAnoBaseAsync(Guid idAtendimento);
       // Task<PagedResult<DenunciaResponseDto>> GetDenunciaCompletoComPaginacaoAsync(int pageNumber, int pageSize);
        Task<PagedResult<DenunciaResponseDto>> GetDenunciaCompletoComPaginacaoAsync(
    int pageNumber, int pageSize, string? searchTerm = null);
        Task<DenunciaResponseDto> ObterRelatorioDenunciaPdf(int codigo, string anoBase);
    }
}
