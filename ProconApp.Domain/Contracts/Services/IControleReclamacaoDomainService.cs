using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IControleReclamacaoDomainService
    {
        Task<ControleReclamacaoResponseDto> Criar(ControleReclamacaoResponseDto request);
    }
}
