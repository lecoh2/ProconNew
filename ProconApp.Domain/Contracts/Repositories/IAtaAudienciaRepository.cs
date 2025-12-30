using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IAtaAudienciaRepository : IBaseRepository<AtaAudiencia, Guid>
    {
        Task<AtaAudiencia> GetById(Guid idReclamacao);
        Task<AtaAudiencia> GetByIdControleAudiencia(Guid idAta);

        Task<AudienciaResponseDto> GetAudienciComGrupoAsync(Guid idAta);
        // Task<AudienciaResponseDto> GetReclamacaoComGrupoReclamantesAsync(Guid idReclamacao);
        Task<AudienciaResponseDto> GetAudienciaConsultaEditcaoAsync(Guid id);
        Task<AudienciaResponseDto> GetAudienciaConsultaEditcaoCodigoAnoAsync(int codigo, string anoBAse);
        Task<List<AudienciaResponseDto>> GetAudienciaConsultaAsync();
        Task<AtaAudiencia> GetRelatorioAudienciaUpdate(Guid idAta);
        Task<List<AudienciaResponseDto>> GetConsultaAudienciaPorPeriodosAsync(DateTime dtInicial, DateTime dtFinal);
        Task<ReclamacaoResponseDto> GetReclamacaoAudiencia(int codigo, string anoBase);
        //Task<AtaAudiencia> ObterRelatorioAudienciaUpdate(Guid idAta);
        Task<AudienciaResponseDto> ObterRelatorioAudiencia(int codigo, string anoBase);
        Task<QuantidadeAudienciaDto> GetQuantidadeAudienciasAsync(string? anoBase = null);
        Task<List<AudienciaResponseDto>> GetUltimas5AudienciasAsync();
        Task<List<AudienciaAgrupada>> GetGraficoAudienciaAsync();

        Task<PagedResult<AudienciaResponseDto>> GetAudienciaCompletoComPaginacaoAsync(
  int pageNumber, int pageSize, string? searchTerm = null);


    }
}
