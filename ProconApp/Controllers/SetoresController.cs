using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;

using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetoresController : ControllerBase
    {
        private readonly ISetoresDomainService _setoresDomainService;
        private readonly IGrupoSetoresDomainService _grupoSetoresDomainService;
        public SetoresController(ISetoresDomainService setoresDomainService, IGrupoSetoresDomainService grupoSetoresDomainService)
        {
            _setoresDomainService = setoresDomainService;
            _grupoSetoresDomainService = grupoSetoresDomainService;
        }
        [HttpPost("cadastrar-setores")]
        public async Task<IActionResult> CriarSetor(SetoresRequestDto dto)
        {
            try
            {
                var setores = await _setoresDomainService.Criar(dto);
                return StatusCode(201, new { Mensagem = "Setor cadastrado", setores });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new { e.Message });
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
        [HttpGet("consultar-setores")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var setor = await _setoresDomainService.ConsultarSetoresOrdem();
                //HTTP 200 (OK)
                return StatusCode(200, setor);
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

        [HttpGet("consultar-setores-por-nome/{nomeSetores}")]
        public async Task<IActionResult> ConsultarSetores(string nomeSetores)
        {
            try
            {
                var setor = await _setoresDomainService.ConsultarSetoresPorNome(nomeSetores);
                //HTTP 200 (OK)
                return StatusCode(200, setor);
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
        [HttpGet("consultar-setores-por-nome")]
        public async Task<IActionResult> ConsultarSetores()
        {
            try
            {
                var setor = await _setoresDomainService.ConsultarSetores();
                //HTTP 200 (OK)
                return StatusCode(200, setor);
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
        [HttpPut("atualizar-setor{id}")]
        public async Task<IActionResult> Atualizar(Guid id, SetoresRequestDto request)
        {
            try
            {
                var nivel = await _setoresDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    Mensagem = "Setor Atualizado",

                    response = nivel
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

        [HttpPost("adicionar-grupo-setor/{idUsuario}/{idSetor}")]
        public async Task<IActionResult> AdicionarGrupoArtigos(Guid idUsuario, Guid idSetor)
        {
            try
            {
                await _grupoSetoresDomainService.AdicionarSetorAsync(idUsuario, idSetor);

                return Ok(new
                {
                    mensagem = "Setor Adiconado"
                });
            }
            catch (ApplicationException e)
            {
                return BadRequest(new
                {
                    mensagem = e.Message,
                    Detalhes = e.InnerException?.Message
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    Mensagem = "Erro interno ao remover reclamante",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpDelete("remover-grupo-setor/{idUsuario}/{idSetor}")]
        public async Task<IActionResult> RemoverGrupoSetor(Guid idUsuario, Guid idSetor)
        {
            try
            {
                var setor = await _grupoSetoresDomainService.RemoverSetorAsync(idUsuario, idSetor);

                return Ok(new
                {
                    mensagem = $"Setor removido com sucesso",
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
                    Mensagem = "Erro interno ao remover artigo",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
    }
}
