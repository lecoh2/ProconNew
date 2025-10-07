using ProconApp.Domain.Models.Dtos.ControleAta;
using ProconApp.Domain.Models.Dtos.ControleNotificaoIntimacao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IControleNotificacaoIntimacaoDomainService
    {
        Task<ControleNotificacaoIntimacaoResponseDto> Criar(ControleNotificacaoIntimacaoResponseDto request);
    }
}
