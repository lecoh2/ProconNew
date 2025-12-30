using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IControleDenunciaRepository : IBaseRepository<ControleDenuncia, Guid>
    {
        Task<int> GetAnoAtualAsync(int anoAtual);
        Task<int> GetUltimoCodigolAsync(int anoAtual);
        Task<ControleDenuncia> ObterRelatorioDenuncia(int codigo, string anoBase);
    }
}
