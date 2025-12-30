using Microsoft.AspNetCore.Http;
using ProconApp.Domain.Models.Dtos.Fotos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IFotosDomainServices
    {
        //Task<string> SaveImage(IFormFile file);
        Task<(string fileName, string relativeUrl)> SaveImageAsync(IFormFile file);
        //Task<FotosResponseDto> CadastrarFotoAsync(FotosRequestDto request);
        // Task<FotosResponseDto> CadastrarFotoAsync(FotosRequestDto request, IFormFile file);
        Task<FotosResponseDto> CadastrarOuAtualizarFotoAsync(FotosRequestDto request, IFormFile file);
    }
}
