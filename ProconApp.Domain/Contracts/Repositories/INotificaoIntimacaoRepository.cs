using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface INotificaoIntimacaoRepository : IBaseRepository<NotificacaoIntimacao, Guid>
    {
        Task<NotificacaoIntimacao> GetById(Guid idNotificacao);

        Task<NotificacaoIntimacao> GetByIdControleReclamacaoNotificacaoIntimacao(Guid idControleReclamacao);

        Task<NotificacaoIntimacao> GetNotificacaoIntimacaoComGrupoReclamacadasAsync(Guid idNotificacao);
       Task<NotificacaoIntimacaoResponseDto> GetNotificacaoIntimacaoComGrupoReclamantesAsync(Guid idNotificacao);
        Task<List<NotificacaoIntimacaoResponseDto>> GetNotificacaoCompletaAsync();
        Task<NotificacaoIntimacaoResponseDto> ObterRelatorioNotificacao(int codigo, string anoBase);
        Task<List<NotificacaoIntimacao>> GetNotificacaoIntimacaoEntreDatasAsync(DateTime inicio, DateTime fim);
        Task<NotificacaoIntimacaoUpdateRequestDto> ObterRelatorioNotificacaoIntimacaoUpdate(Guid idNotificacao);
        Task<NotificacaoIntimacaoResponseDto> GetConsultaNotificaoIntimacaoAsync(int codigo, string anobase);
        Task<List<NotificacaoIntimacaoResponseDto>> GetConsultaNotificaoIntimacaoAsync();
        Task<ReclamacaoResponseDto> ConsultarReclamacaoNotificacao(int codigo, string anoBAse);
        Task<NotificacaoIntimacao> ObterRelatorioNotificacaoUpdate(Guid idNotificacao);
    }
}
