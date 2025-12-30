using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.Nivel;


namespace ProconApp.Domain.Contracts.Services
{
    public interface IArtigoDomainService
    {
        Task<ArtigoResponseDto> Criar(ArtigoRequestDto resquest);
        Task<List<ArtigoResponseDto>> ConsultarArtigoOrdem();
        Task<List<ArtigoResponseDto>> ConsultarArtigo();
        Task<ArtigoResponseDto> ConsultarArtigoPorId(Guid id);
        Task<ArtigoRequestDto> Alterar(Guid id, ArtigoRequestDto request); 
    }
}
