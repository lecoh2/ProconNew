using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IControleReclamacaoRepository : IBaseRepository<ControleReclamacao, Guid>
    {
        Task<int> GetAnoAtualAsync(int anoAtual);
        Task<int> GetUltimoCodigolAsync(int anoAtual);
       // Task<ControleReclamacao> ObterRelatorioReclamacao(int codigo, string anoBase);
        //Task<ControleReclamacao> ObterRelatorioReclamacao(int codigo, string anoBase);
    }
}
