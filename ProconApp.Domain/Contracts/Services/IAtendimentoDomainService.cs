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
    public interface IAtendimentoDomainService
    {
        Task<AtendimentoResponseDto> Criar(AtendimentoRequestDto request);
        Task<AtendimentoResponseDto> CriarPJ(AtendimentoRequestDto request);
        //  Task<UsuarioResponseDto> ObterPorId(Guid idPessoa);
        Task<List<AtendimentoResponseDto>> ConsultarAtendimento();

        Task<QuantidadeAtendimentosDto> ConsultarQuantidadeAtendimentos(string? anoBase = null);
        Task<List<AtendimentoResponseDto>> ConsultarAtendimentoPorId(Guid id);
        Task<List<AtendimentoResponseDto>> ConsultarAtendimentoPjPorId(Guid id);
        //Task<PagedResult<AtendimentoResponseDto>> ConsultarAtendimentoComPaginacao(int pageNumber, int pageSize);
        Task<PagedResult<AtendimentoResponseDto>> ConsultarAtendimentoComPaginacao(
  int pageNumber,
  int pageSize,
  string? searchTerm = null); // adiciona searchTerm

        Task<PagedResult<AtendimentoResponseDto>> ConsultarAtendimentoPJComPaginacao(
  int pageNumber,
  int pageSize,
  string? searchTerm = null); // adiciona searchTerm
        Task<AtendimentoUpdateRequestDto> AlterarAtendimento(Guid id, AtendimentoUpdateRequestDto request);
        Task<AtendimentoUpdateRequestDto> AlterarAtendimentoPJ(Guid id, AtendimentoUpdateRequestDto request);
        Task<MemoryStream> ObterRelatorioAtendimento(int codigo, string anoBase);
        Task<MemoryStream> ObterRelatorioAtendimentoPJ(int codigo, string anoBase);
        
        // Task<List<HorarioDisponivelDto>> ConsultarHorariosDisponiveisAsync(DateTime dataInicial, DateTime dataFinal);
        Task<AtendimentoResponseDto> ConsultarEditarAtendimento(int codigo, string anoBase);
        Task<List<AtendimentoResponseDto>> ConsultarAtendimentoPorPerido(DateTime dtInicial, DateTime dtFinal);

        Task<AtendimentoResponseDto> ConsultarReclamacaAtendimento(int codigo, string anoBase);
        Task<AtendimentoResponseDto> ConsultarGrupoAtendimentoReclamacao(Guid idAtendimento);
        Task<List<GraficoAtendimentoDto>> ConsultarGraficAtendimento();
        Task<List<AtendimentoResponseDto>> Consultar5UltimosAtendimento();


    }
}
