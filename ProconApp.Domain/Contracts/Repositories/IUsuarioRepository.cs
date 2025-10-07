using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IUsuarioRepository : IBaseRepository<Usuario, Guid>
    {
        Task<Usuario> GetById(Guid idUsaurio);
        Task<ICollection<Usuario>> GetUsuariosComRelacionamentosAsync();
        Task<Usuario> GetUsuarioComGrupoSetoresAsync(Guid idPessoa);
        Task<bool> VerifyLogin(string login);
        Task<AutenticarUsuarioResponseDto> AutenticarUsuario(AutenticarUsuarioRequestDto dto);
        Task<Usuario> GetUsuarioLoginAndSenha(string login, string senha);
    }
}
