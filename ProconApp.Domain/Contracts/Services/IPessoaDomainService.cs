
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IPessoaDomainService
    {
        Task<PessoaFisicaResponseDto> Criar(PessoaFisicaRequestDto request);
        Task<PessoaJuridicaResponseDto> CriarPessoaJuridica(PessoaJuridicaRequestDto request);
        Task<List<PessoaFisicaResponseDto>> ConsultarPessoaFisica(string nome);
        Task<PessoaFisicaResponseDto> ConsultarPessoaFisicaPorId(Guid? idPessoa);
        Task<PessoaJuridicaResponseDto> ConsultarPessoaJuridicaPorId(Guid? idPessoa);
        Task<List<PessoaFisicaResponseDto>> ConsultarPessoaTodasFisica();
        Task<PagedResult<PessoaFisicaResponseDto>> ConsultarPessoaFisicaCompletaComPaginacaoAsync(
      int pageNumber,
      int pageSize,
      string? searchValue = null,
      string? sortColumn = null,
      string? sortDirection = null);
        Task<PagedResult<PessoaJuridicaResponseDto>> ConsultarPessoaJuridicaCompletaComPaginacaoAsync(
       int pageNumber,
       int pageSize,
       string? searchValue = null,
       string? sortColumn = null,
       string? sortDirection = null);
        Task<List<PessoaJuridicaResponseDto>> ConsultarPessoaJuridica(string nome);
        Task<List<PessoaJuridicaResponseDto>> ConsultarTodasPessoaJuridica();
        Task<PessoaFisicaUpdateRequestDto> AlterarPessoaFisica(Guid id, PessoaFisicaUpdateRequestDto request);
        Task<PessoaJuridicaUpdateRequestDto> AlterarPessoaJuridica(Guid id, PessoaJuridicaUpdateRequestDto request);
        Task<PessoaFisicaResponseDto> ConsultarPessoaFisicaCpfEmailNome(string cpf, string email, string nome);
        Task<PessoaJuridicaResponseDto> ConsultarPessoaJuridicaCnpjEmailNome(string cnpj, string email, string nome);
    }
}
