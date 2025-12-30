using FastReport.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Services;
using System.ComponentModel.DataAnnotations;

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
        public async Task<IActionResult> CriarUsuario(UsuarioRequestDto dto)
        {
            try
            {
                var usuario = await _usuarioDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"Usuário {usuario.Pessoa.Nome} cadastrado.",
                    Dados = usuario 
                });
            }
            catch (ValidationException e)
            {
                return StatusCode(400, new
                {
                    mensagem = e.Message
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new
                {
                    mensagem = e.Message,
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
        [HttpGet("consultar-usuarios-por-id/{id}")]
        public async Task<IActionResult> ConsultarUsuarios(Guid id)
        {
            try
            {
                var pessoa = await _usuarioDomainService.ConsultarUsuarios(id);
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
        public async Task<IActionResult> AutenticarUsuario([FromBody] AutenticarUsuarioRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    sucesso = false,
                    mensagem = "Requisição inválida. Verifique os campos enviados.",
                    erros = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });

            try
            {
                // 🔹 Captura o IP real (considerando proxy reverso)
                var clientIp = Request.Headers.ContainsKey("X-Forwarded-For")
                    ? Request.Headers["X-Forwarded-For"].FirstOrDefault()
                    : HttpContext.Connection.RemoteIpAddress?.ToString();

                clientIp ??= "IP não identificado";

                // 🔹 Captura o User-Agent (navegador / dispositivo)
                var userAgent = Request.Headers["User-Agent"].FirstOrDefault() ?? "UserAgent não informado";

                // 🔹 Chama o serviço de autenticação
                var response = await _usuarioDomainService.AutenticarUsuario(dto, clientIp, userAgent);

                // 🔹 Retorno padronizado para sucesso
                return StatusCode(201, new
                {
                    sucesso = true,
                    mensagem = "Usuário autenticado com sucesso.",
                    dados = response
                });
            }
            catch (ApplicationException ex)
            {
                // ⚠️ Erros esperados (credenciais inválidas, conta bloqueada, etc.)
                var mensagemErro = ex.Message switch
                {
                    "Conta bloqueada. Entre em contato com o administrador." => "Conta bloqueada. Entre em contato com o administrador.",
                    "Credenciais inválidas." => "Credenciais inválidas.",
                    _ => "Falha na autenticação. Verifique seus dados. Conta bloqueada!"
                };

                return Unauthorized(new
                {
                    sucesso = false,
                    mensagem = mensagemErro
                });
            }
            catch (Exception ex)
            {
                // ⚠️ Erros inesperados (banco, mapeamento, etc.)
                return StatusCode(500, new
                {
                    sucesso = false,
                    mensagem = "Erro interno no servidor. Tente novamente mais tarde.",
                    erro = ex.Message
                });
            }
        }




        private string GetClientIp()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                ip = Request.Headers["X-Forwarded-For"].FirstOrDefault();

            return ip ?? "IP não identificado";
        }

        [HttpGet("consultar-usuarios-por-id-perfil/{id}")]
        public async Task<IActionResult> ConsultarUsuariosPerfil(Guid id)
        {
            try
            {
                var pessoa = await _usuarioDomainService.ConsultarUsuariosPerfil(id);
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
        [HttpGet("consultar-graficos-atendimento-usuarios")]
        public async Task<IActionResult> ConsultarGraficoAtendimentoUsuario()
        {
            var resultado = await _usuarioDomainService.ConsultarGraficoUsuariosEstagiarios();
            return Ok(resultado);
        }
        [HttpGet("consultar-graficos-atendimento-usuarios-porAno")]
        public async Task<IActionResult> ConsultarGraficoAtendimentoUsuarioPoAno()
        {
            var resultado = await _usuarioDomainService.ConsultarGraficoUsuariosEstagiariosAnual();
            return Ok(resultado);
        }

    }
}
