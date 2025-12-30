using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IPaAdimDomainService
    {
        
        Task<PaAdminResponseDto> Criar(PaAdminRequestDto request);
        //  Task<UsuarioResponseDto> ObterPorId(Guid idPessoa);
        Task<List<PaAdminResponseDto>> ConsultarPaAdmin();
        Task<PaAdminResponseDto> ConsultarPaAdmin(Guid id);
        Task<PaAdminUpdateRequestDto> AlterarPaAdmin(Guid id, PaAdminUpdateRequestDto request);
        Task<ReclamacaoResponseDto> ConsultarReclamacaPa(int codigo, string anoBase);
        Task<List<GraficoBarraPaDto>> ConsultarGraficoBarraPa();
    }
}
