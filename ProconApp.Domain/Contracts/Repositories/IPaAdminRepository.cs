using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IPaAdminRepository : IBaseRepository<PaAdmin, Guid>
    {
        Task<PaAdmin> GetById(Guid idPa);
        Task<PaAdmin> GetByNumeroAsync ( string PaNumero); 
        Task<PaAdminResponseDto> GetPaAdminCompletoAsync(Guid IdPa);
        Task<List<PaAdminResponseDto>> GetPaAdminCompletoAsync();
        Task<PaAdmin> ObterRelatorioPaAdminUpdate(Guid idpa);
        Task<ReclamacaoResponseDto> GetReclamacaoPa(int codigo, string anoBase);
        Task<PaAdmin> GetNumeroAnoProcessoAdministrativoAsync(string paNumero, string ano);
        Task<List<PaAgrupdado>> ConsultarGraficoBarraPaAsync();
    }
}
