using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NivelController : ControllerBase
    {
        private INivelDomainService _nivelDomainService;
        private IGrupoNiveisDomainService _grupoNiveisDomainService;
        //construtor para injeção de dependecia
        public NivelController(INivelDomainService nivelDomainService, IGrupoNiveisDomainService grupoNivelDomainService)
        {
            _nivelDomainService = nivelDomainService;
            _grupoNiveisDomainService = grupoNivelDomainService;
        }
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(NivelRequestDto dto)
        {
            try
            {
                var nivel = await _nivelDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    Mensagem = "Nivel cadastrardo",

                    response = nivel
                });
            }
            catch (ApplicationException e)
            {

                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { e.Message });
            }
        }

        [HttpGet("consultar-nivel")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var nivel = await _nivelDomainService.ConsultarNivelOrdem();
                return StatusCode(200, nivel);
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

        [HttpPut("atualizar-nivel{id}")]
        public async Task<IActionResult> Atualizar(Guid id, NivelRequestDto request)
        {
            try
            {
                var nivel = await _nivelDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    Mensagem = "Nivel Atualizado",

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

        [HttpGet("consultar-nivel-por-nome/{nomeNivel}")]
        public async Task<IActionResult> ConsultarSetores(string nomeNivel)
        {
            try
            {
                var setor = await _nivelDomainService.ConsultarNivelPorNome(nomeNivel);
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
        [HttpPost("adicionar-grupo-nivel/{idUsuario}/{idNivel}")]
        public async Task<IActionResult> AdicionarGrupoArtigos(Guid idUsuario, Guid idNivel)
        {
            try
            {
                await _grupoNiveisDomainService.AdicionarNivelAsync(idUsuario, idNivel);

                return Ok(new
                {
                    Mensagem = "Nivel Adiconado"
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

        [HttpDelete("remover-grupo-nivel/{idUsuario}/{idNivel}")]
        public async Task<IActionResult> RemoverGrupoNivel(Guid idUsuario, Guid idNivel)
        {
            try
            {
                var artigo = await _grupoNiveisDomainService.RemoverNivelAsync(idUsuario, idNivel);

                return Ok(new
                {
                    mensagem = $"Artigo {artigo} removido com sucesso",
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

