using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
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
    public interface IReclamacaoRepository : IBaseRepository<Reclamacao, Guid>
    {
        Task<Reclamacao> GetById(Guid idReclamacao);
        Task<Reclamacao> GetByIdControleReclamacao(Guid idReclamacao);
        Task<Reclamacao> GetByIdControleReclamacaoNotificacao(Guid idControleReclamacao);
        //Task<PagedResult<ReclamacaoResponseDto>> GetReclamacaoCompletaComPaginacaoAsync(int pageNumber, int pageSize);

        Task<PagedResult<ReclamacaoResponseDto>> GetReclamacaoCompletoComPaginacaoAsync(
    int pageNumber, int pageSize, string? searchTerm = null);
        Task<Reclamacao> GetReclamacaoComGrupoReclamacadasAsync(Guid idReclamacao);
        Task<ReclamacaoResponseDto> GetReclamacaoComGrupoReclamantesAsync(Guid idReclamacao);
        Task<List<ReclamacaoResponseDto>> GetReclamacaoCompletaAsync();
        Task<ReclamacaoResponseDto> GetReclamacaoCompletaAsync(Guid id);
        Task<ReclamacaoResponseDto> ObterRelatorioReclamacao(int codigo, string anoBase);
        Task<List<Reclamacao>> GetReclamacoesEntreDatasAsync(DateTime inicio, DateTime fim);
        Task<Reclamacao> ObterRelatorioReclamacaoUpdate(Guid idReclamacao);
        Task<ReclamacaoResponseDto> GetReclamacaoConsultaEditcaoAsync(int codico, string anoBase);
        Task<Reclamacao> AtendimentoExist(Guid idAtendimento);

        Task<QuantidadeReclamacaoDto> GetQuantidadeReclamacaoAsync(string? anoBase = null);

       Task<List<ReclamacaoAgrupada>> ConsultarGraficoBarraReclamacaoAsync();
        Task<List<ReclamacaoResponseDto>> GetUltimas5ReclamacoesAsync();

    }
}

