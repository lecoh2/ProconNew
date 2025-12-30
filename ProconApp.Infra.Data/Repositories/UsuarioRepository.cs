using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class UsuarioRepository : BaseRepository<Usuario, Guid>, IUsuarioRepository
    {
        public UsuarioRepository(SqlServerContext context) : base(context) { }



        public async Task<ICollection<Usuario>> GetUsuariosComRelacionamentosAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Pessoa) // traz Pessoa (Física ou Jurídica)
                .Include(u => u.GrupoSetores)
                    .ThenInclude(ga => ga.Setor) // inclui Setor do GrupoAcesso
                .Include(u => u.GrupoNiveis)
                  .ThenInclude(ga => ga.Niveis) // inclui Nível do GrupoAcesso
                .ToListAsync();
        }
        public async Task<Usuario?> GetUsuariosComRelacionamentosAsync(Guid id)
        {
            return await _context.Usuarios
                .Include(u => u.Pessoa) // inclui Pessoa (Física ou Jurídica)
                .Include(u => u.GrupoSetores)
                    .ThenInclude(gs => gs.Setor) // inclui Setor do GrupoAcesso
                .Include(u => u.GrupoNiveis)
                    .ThenInclude(gn => gn.Niveis) // inclui Nível do GrupoAcesso               
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }
        public async Task<Usuario?> GetUsuariosComRelacionamentosPerfilAsync(Guid id)
        {
            return await _context.Usuarios
                .Include(u => u.Pessoa)
                    .ThenInclude(p => p.Endereco) // ✅ Inclui o endereço da pessoa
                .Include(u => u.Pessoa)
                    .ThenInclude(p => p.Sexo) // ✅ Inclui o sexo da pessoa
                .Include(u => u.GrupoSetores)
                    .ThenInclude(gs => gs.Setor)
                .Include(u => u.GrupoNiveis)
                    .ThenInclude(gn => gn.Niveis)
                .Include(u => u.Fotos) // ✅ traz a foto se houver
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }
        public async Task<List<UsuarioAtendimentoPorMesDto>> GetAtendimentosEstagiariosPorMesAsync()
        {
            var anoAtual = DateTime.Now.Year;

            var resultado = await _context.Atendimento
                .Include(a => a.Usuario)
                    .ThenInclude(u => u.GrupoNiveis)
                        .ThenInclude(gn => gn.Niveis)
                .Where(a =>
                    a.DataCadastro.HasValue &&
                    a.DataCadastro.Value.Year == anoAtual &&
                    a.Usuario.GrupoNiveis.Any(gn => gn.Niveis.NomeNivel == "Estagiários"))
                .GroupBy(a => new
                {
                    Mes = a.DataCadastro.Value.Month,
                    UsuarioId = a.Usuario.IdUsuario,
                    NomeUsuario = a.Usuario.Login
                })
                .Select(g => new UsuarioAtendimentoPorMesDto
                {
                    Mes = g.Key.Mes,
                    IdUsuario = g.Key.UsuarioId,
                    NomeUsuario = g.Key.NomeUsuario,
                    QuantidadeAtendimentos = g.Count()
                })
                .OrderBy(g => g.Mes)
                .ThenByDescending(g => g.QuantidadeAtendimentos)
                .ToListAsync();

            return resultado;
        }
        public async Task<List<UsuarioAtendimentoPorMesDto>> GetAtendimentosEstagiariosPorAnoAsync()
        {
            var anoAtual = DateTime.Now.Year;

            var resultado = await _context.Atendimento
                .Include(a => a.Usuario)
                    .ThenInclude(u => u.GrupoNiveis)
                        .ThenInclude(gn => gn.Niveis)
                .Where(a =>
                    a.DataCadastro.HasValue &&
                    a.DataCadastro.Value.Year == anoAtual &&
                    a.Usuario.GrupoNiveis.Any(gn => gn.Niveis.NomeNivel == "Estagiários"))
                .GroupBy(a => new
                {
                    UsuarioId = a.Usuario.IdUsuario,
                    NomeUsuario = a.Usuario.Login
                })
                .Select(g => new UsuarioAtendimentoPorMesDto
                {
                    IdUsuario = g.Key.UsuarioId,
                    NomeUsuario = g.Key.NomeUsuario,
                    QuantidadeAtendimentos = g.Count()
                })
                .OrderByDescending(g => g.QuantidadeAtendimentos)
                .ToListAsync();

            return resultado;
        }

        public async Task<Usuario?> GetUsuarioComGrupoSetoresAsync(Guid idPessoa)
        {
            return await _context.Usuarios
                 .Include(u => u.Pessoa) // traz Pessoa (Física ou Jurídica)
                .Include(u => u.GrupoSetores)
                    .ThenInclude(ga => ga.Setor) // inclui Setor do GrupoAcesso
                                                 //.Include(u => u.GrupoAcessos)
                                                 //    .ThenInclude(ga => ga.Nivel) // inclui Nível do GrupoAcesso
                .FirstOrDefaultAsync(u => u.IdPessoa == idPessoa);
        }


        public async Task<Usuario> GetById(Guid idUsuario)
        {
            return _context.Set<Usuario>().Find(idUsuario);
        }

        // Buscar usuário apenas pelo login
        public async Task<Usuario?> GetUsuarioByLoginAsync(string login)
        {
            return await _context.Set<Usuario>()
                .Include(u => u.Pessoa)
                    .ThenInclude(p => p.Sexo)
                .Include(u => u.GrupoNiveis)
                    .ThenInclude(gn => gn.Niveis)
                .FirstOrDefaultAsync(u => u.Login == login);
        }


        public async Task<bool> VerifyLogin(string login)
        {
            return await _context.Set<Usuario>().AnyAsync(u => u.Login == login);
        }
        public async Task<Usuario?> GetUsuarioLoginAndSenha(string login, string senha)
        {
            return await _context.Set<Usuario>()
                .Include(u => u.Pessoa)           // Inclui a pessoa física
                    .ThenInclude(p => p.Sexo)     // Inclui o sexo da pessoa
                .Include(u => u.GrupoNiveis)      // Inclui grupos de níveis
                    .ThenInclude(gn => gn.Niveis) // Inclui detalhes dos níveis
                .FirstOrDefaultAsync(u => u.Login == login && u.Senha == senha);
        }


        public async Task<AutenticarUsuarioResponseDto> AutenticarUsuario(AutenticarUsuarioRequestDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
