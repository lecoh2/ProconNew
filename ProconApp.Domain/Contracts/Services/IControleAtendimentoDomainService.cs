using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.ControleAtendimentos;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IControleAtendimentoDomainService
    {
        Task<ControleAtendimentoResponseDto> Criar(ControleAtendimentoResponseDto request);
    }
}
