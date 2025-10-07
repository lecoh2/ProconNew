using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Services;

namespace ProconApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioDomainService _usuarioDomainService;
        public UsuarioController(IUsuarioDomainService usuarioDomainService)
        {
            _usuarioDomainService = usuarioDomainService;
        }
        [HttpPost("cadastrar-usuario")]
        public async Task<IActionResult> CriarUsuario(string? cpf, string? email, string? nome, UsuarioRequestDto dto)
        {
            try
            {
                var usuarioResponse = await _usuarioDomainService.Criar(cpf, email, nome, dto);
                return StatusCode(201, new
                {
                    Mensagem = "Usuário cadastrado",
                    Dados = usuarioResponse  // <--- nomeado para evitar que serializador use "usuario"
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new
                {
                    Mensagem = e.Message,
                    Detalhes = e.InnerException?.Message
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpGet("consultar-usuarios")]
        public async Task<IActionResult> ConsultarUsuarios()
        {
            try
            {
                var pessoa = await _usuarioDomainService.ConsultarUsuarios();
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
            }
            catch (ApplicationException e)
            {
                //HTTP 400 (BAD REQUEST)
                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                //HTTP 500 (INTERNAL SERVER ERROR)
                return StatusCode(500, new { e.Message });
            }
        }
        [HttpPut("atualizar-usaurio{idPessoa}")]
        public async Task<IActionResult> AtualizarUsuario(Guid idPessoa, UsuarioUpdateRequestDto request)
        {
            try
            {
                var usuario = await _usuarioDomainService.AlterarUsuario(idPessoa, request);
                return StatusCode(201, new
                {
                    Mensagem = "Usuario Atualizado",

                    response = usuario
                });
            }
            catch (ApplicationException e)
            {
                //HTTP 400 (BAD REQUEST)
                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                //HTTP 500 (INTERNAL SERVER ERROR)
                return StatusCode(500, new { e.Message });
            }
        }
        [HttpPost("autenticar-usuario")]
        public async Task<IActionResult> AutenticarUsaurio(AutenticarUsuarioRequestDto dto)
        {
            try
            {
                var usuarioResponse = await _usuarioDomainService.AutenticarUsuario(dto);
                return StatusCode(201, new
                {
                    Mensagem = "Usuario Autenticado",
                    Dados = usuarioResponse  // <--- nomeado para evitar que serializador use "usuario"
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(401, new { e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { e.Message });
            }
        }


    }
}
