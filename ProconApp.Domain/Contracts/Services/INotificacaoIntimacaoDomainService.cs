using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface INotificacaoIntimacaoDomainService
    {
        Task<NotificacaoIntimacaoResponseDto> Criar(NotificacaoIntimacaoRequestDto request);
        Task<NotificacaoIntimacaoResponseDto> ConsultarNotificacaoIntimacao(int codigo, string anobase);
        Task<List<NotificacaoIntimacaoResponseDto>> ConsultarNotificacaoIntimacao();
        Task<NotificacaoIntimacaoResponseDto> ConsultarNotificacaoIntimacao(Guid id);
        Task<NotificacaoIntimacaoUpdateRequestDto> AlterarNotificacaoIntimacao(Guid id, NotificacaoIntimacaoUpdateRequestDto request);
        Task<List<GraficoNotificacaoDto>> ConsultarGraficoNotificacao();
        Task<MemoryStream> ObterRelatorioNotificao(int codigo, string anoBase);
    }
}
