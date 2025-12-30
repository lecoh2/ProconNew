using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IUsuarioRepository : IBaseRepository<Usuario, Guid>
    {
        Task<Usuario> GetById(Guid idUsaurio);
        Task<ICollection<Usuario>> GetUsuariosComRelacionamentosAsync();
        Task<Usuario> GetUsuariosComRelacionamentosAsync(Guid id);
        Task<Usuario> GetUsuariosComRelacionamentosPerfilAsync(Guid id); 
        Task<Usuario> GetUsuarioComGrupoSetoresAsync(Guid idPessoa);
        Task<bool> VerifyLogin(string login);
        Task<AutenticarUsuarioResponseDto> AutenticarUsuario(AutenticarUsuarioRequestDto dto);
        Task<Usuario> GetUsuarioLoginAndSenha(string login, string senha);
        Task<List<UsuarioAtendimentoPorMesDto>> GetAtendimentosEstagiariosPorMesAsync();
        Task<List<UsuarioAtendimentoPorMesDto>> GetAtendimentosEstagiariosPorAnoAsync();

        Task<Usuario?> GetUsuarioByLoginAsync(string login);
    }
}
