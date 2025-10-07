using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IPessoaHistoricoDomainService
    {
        Task<List<PessoaHistoricoResponseDto>> ConsultarPessoaHistorico(Guid idPessoa);
        Task<List<PessoaJuridicaHistoricoResponseDto>> ConsultarPessoaJuridicaHistorico(Guid idPessoa);
    }
}
