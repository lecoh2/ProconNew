using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Dtos.Usuario;

namespace ProconApp.Domain.Contracts.Services
{
    public interface IUsuarioDomainService
    {
        Task<UsuarioResponseDto> Criar(UsuarioRequestDto request);
        //  Task<UsuarioResponseDto> ObterPorId(Guid idPessoa);
        Task<List<UsuarioResponseDto>> ConsultarUsuarios();
        Task<UsuarioResponseDto> ConsultarUsuarios(Guid id);
        Task<UsuarioResponseDto> ConsultarUsuariosPerfil(Guid id);
        
        Task<UsuarioUpdateRequestDto> AlterarUsuario(Guid id, UsuarioUpdateRequestDto request);
        Task<AutenticarUsuarioResponseDto> AutenticarUsuario(AutenticarUsuarioRequestDto request, string ip, string userAgent);
        Task<List<UsuarioAtendimentoPorMesDto>> ConsultarGraficoUsuariosEstagiarios();
        Task<List<UsuarioAtendimentoPorMesDto>> ConsultarGraficoUsuariosEstagiariosAnual();
    }
}
