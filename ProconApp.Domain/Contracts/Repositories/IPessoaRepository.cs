using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IPessoaRepository : IBaseRepository<Pessoa, Guid>
    {
        Task<bool> CpfInUseAsync(string cpf);
        // Task<Pessoa> ObterPorCpfAsync(string cpf);
        Task<bool> EmailInUseAsync(string email);
        Task<bool> CnpjInUseAsync(string cpf);
        Task<bool> RgInUseAsync(string cpf);
        Task<Pessoa> GetById(Guid idPessoa);
        Task<Pessoa> GetByCpf(Guid cpf);
        Task<Pessoa> GetByCnpj(Guid cnpj);
        Task<PessoaFisica> ConsultarPorCpfEmailNome(string? cpf, string? email, string? nome);
        Task<PessoaJuridica> ConsultarPorCnpjEmailNome(string? cnpj, string? email, string? nome);
        Task<List<PessoaFisica>> GetPessoasFisicasComRelacionamentosAsync(string nome);
        Task<PessoaFisica> GetPessoasFisicasComIdRelacionamentosAsync(Guid idPessoa);
        Task<PessoaJuridica> GetPessoasJuridicaComIdRelacionamentosAsync(Guid idPessoa);
        Task<List<PessoaFisica>> GetPessoasFisicasTodasComRelacionamentosAsync();
       // Task<PagedResult<PessoaFisicaResponseDto>> GetPessoaFisicaCompletaComPaginacaoAsync(
       //int pageNumber,
       //int pageSize,
       //string? searchValue = null,
       //string? sortColumn = null,
       //string? sortDirection = null);

        Task<PagedResult<PessoaFisicaResponseDto>> GetPessoaFisicaCompletaComPaginacaoAsync(
int pageNumber, int pageSize, string? searchTerm = null);

        //Task<PagedResult<PessoaJuridicaResponseDto>> GetPessoaJuridicaCompletaComPaginacaoAsync(
        //int pageNumber,
        //int pageSize,
        //string? searchValue = null,
        //string? sortColumn = null,
        //string? sortDirection = null);

        Task<PagedResult<PessoaJuridicaResponseDto>> GetPessoaJuridicaCompletaComPaginacaoAsync(
int pageNumber, int pageSize, string? searchTerm = null);
        Task<List<PessoaJuridica>> GetPessoasJuridicaComRelacionamentosAsync(string nome);
        Task<List<PessoaJuridica>> GetPessoasTodasJuridicaComRelacionamentosAsync();

    }
}
