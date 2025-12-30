using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Endereco;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IControleTriagemDomainService
    {
        Task<ControleDenunciaResponseDto> Criar(ControleDenunciaResponseDto request);
      
    }
}
