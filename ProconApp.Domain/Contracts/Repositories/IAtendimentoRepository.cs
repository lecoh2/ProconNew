using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IAtendimentoRepository : IBaseRepository<Atendimento, Guid>
    {
        Task<Atendimento> GetById(Guid idAtendimento);
        Task<Atendimento> GetByIdControleAtendimento(Guid idAtendimento);
        Task<List<AtendimentoResponseDto>> GetAtendimentoComGrupoReclamacadasAsync();
        Task<QuantidadeAtendimentosDto> GetQuantidadeAtendimentosAsync(string? anoBase = null);
        Task<Atendimento> GetByCodigoAnoBaseAtendimento(int codigo, string anoBAse);

        Task<AtendimentoResponseDto> GetAtendimentoComGrupoReclamantesAsync(Guid idAtendimento);
        Task<List<AtendimentoResponseDto>> GetAtendimentoCompletaAsync();
        Task<List<AtendimentoResponseDto>> GetAtendimentoCompletaByIdAsync(Guid id);
        Task<List<AtendimentoResponseDto>> GetAtendimentoCompletoPJByIdAsync(Guid id);
        Task<PagedResult<AtendimentoResponseDto>> GetAtendimentoCompletoComPaginacaoAsync(
int pageNumber, int pageSize, string? searchTerm = null);
        Task<PagedResult<AtendimentoResponseDto>> GetAtendimentoCompletoPJComPaginacaoAsync(
int pageNumber, int pageSize, string? searchTerm = null);
        Task<AtendimentoResponseDto> ObterRelatorioAtendimento(int codigo, string anoBase);
        Task<AtendimentoResponseDto> ObterRelatorioAtendimentoPJ(int codigo, string anoBase);
        Task<List<Atendimento>> GetAtendimentoEntreDatasAsync(DateTime inicio, DateTime fim);
        Task<Atendimento> ObterRelatorioAtendimentoUpdate(Guid idAtendimento);
        Task<Atendimento> ObterRelatorioAtendimentoUpdatePJ(Guid idAtendimento);
        Task<AtendimentoResponseDto> GetAtendimentoConsultaEditcaoAsync(int codigo, string anoBase);
        Task<List<AtendimentoResponseDto>> GetAtendimentoPorPeriodosAsync(DateTime dtInicial, DateTime dtFinal);
        Task<AtendimentoResponseDto> ConsultarReclamacaAtendimento(int codigo, string anoBase);
        Task<AtendimentoResponseDto> GetGrupoAtendimentoReclamacao(Guid idAtendimento);
        Task<List<AtendimentoAgrupado>> GetGraficoAtendimentoAsync();

        Task<(int? Codigo, string? AnoBase)> ObterCodigoEAnoBaseAsync(Guid idAtendimento);
        Task<List<AtendimentoResponseDto>> GetUltimas5AtendimentosAsync();
    }
}
