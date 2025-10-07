using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface INotificacaoIntimacaoHistoricoDomainService
    {
        Task<List<NotificacaoIntimacaoHistoricoResponseDto>> ConsultarNotificacaoIntimacaoHistorico(Guid id);
    }
}
