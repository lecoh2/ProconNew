using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.ControleAta;


namespace ProconApp.Domain.Contracts.Services
{
    public interface IControleAtaDomainService
    {
        Task<ControleAtaResponseDto> Criar(ControleAtaResponseDto request);
    }
}
