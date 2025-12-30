using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IAudienciaDomainService
    {
        Task<AudienciaResponseDto> Criar(AudienciaRequestDto request);
        Task<AudienciaResponseDto> ConsultarEditarAudiencia(Guid id);
        Task<AudienciaResponseDto> ConsultarEditarAudienciaCodigoAno(int codigo, string anoBase);
        Task <List<AudienciaResponseDto>> ConsultarAudiencia();
        Task<AudienciaUpdateResponseDto> AlterarAudiencia(Guid id, AudienciaUpdateRequestDto request);
        Task<List<AudienciaResponseDto>> ConsultarAudienciasPorPerido(DateTime dtInicial, DateTime dtFinal);
        Task<ReclamacaoResponseDto> ConsultarReclamacaAudiencia(int codigo, string anoBase);
        Task<MemoryStream> ObterRelatorioAudiencia(int codigo, string anoBase);
        Task<QuantidadeAudienciaDto> ConsultarQuantidadeAudiencia(string? anoBase = null);
        Task<List<AudienciaResponseDto>> Consultar5UltimasAudiencia();
        Task<List<GraficoAudienciaDto>> ConsultarGraficoAudiencia();
        Task<PagedResult<AudienciaResponseDto>> ConsultarAudienciaComPaginacao(
int pageNumber,
int pageSize,
string? searchTerm = null); // adiciona searchTerm
    }
}
