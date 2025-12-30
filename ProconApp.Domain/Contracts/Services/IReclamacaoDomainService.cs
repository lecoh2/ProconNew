using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IReclamacaoDomainService
    {
        Task<ReclamacaoResponseDto> Criar(ReclamacaoRequestDto request);
        //  Task<UsuarioResponseDto> ObterPorId(Guid idPessoa);
        Task<List<ReclamacaoResponseDto>> ConsultarReclamacao();
        Task<ReclamacaoResponseDto> ConsultarReclamacao(Guid id);
        //Task<PagedResult<ReclamacaoResponseDto>> ConsultarReclamacaoComPaginacao(int pageNumber, int pageSize);
        Task<PagedResult<ReclamacaoResponseDto>> ConsultarReclamacaoComPaginacao(
int pageNumber,
int pageSize,
string? searchTerm = null); // adiciona searchTerm
        Task<ReclamacaoUpdateRequestDto> AlterarReclamacao(Guid id, ReclamacaoUpdateRequestDto request);
        Task<MemoryStream> ObterRelatorioReclamacao(int codigo, string anoBase);
        Task<List<HorarioDisponivelDto>> ConsultarHorariosDisponiveisAsync(DateTime dataInicial, DateTime dataFinal);
        Task<ReclamacaoResponseDto> ConsultarEditarReclamacao(int codigo, string anoBase);

        Task<QuantidadeReclamacaoDto> ConsultarQuantidadeReclamacao(string? anoBase = null);
        Task<List<GraficoBarraReclamacaoDto>> ConsultarGraficoBarraReclamacao();
        Task<List<ReclamacaoResponseDto>> Consultar5UltimasReclamacoes();


    }
}
