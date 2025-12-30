using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtigoController : ControllerBase
    {
        private IArtigoDomainService _artigoDomainService;
        //construtor para injeção de dependecia
        public ArtigoController(IArtigoDomainService artigoDomainService)
        {
            _artigoDomainService = artigoDomainService;
        }
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(ArtigoRequestDto dto)
        {
            try
            {
                var artigo = await _artigoDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"Artigo {artigo.Titulo} cadastrado.",

                    response = artigo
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

        [HttpGet("consultar-artigo/{titulo}")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var artigo = await _artigoDomainService.ConsultarArtigoOrdem();
                return StatusCode(200, artigo);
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
        [HttpGet("consultar-artigo-por-id/{id}")]
        public async Task<IActionResult> BuscarPorId(Guid id)
        {
            try
            {
                var artigo = await _artigoDomainService.ConsultarArtigoPorId(id);
                return StatusCode(200, artigo);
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
        [HttpGet("consultar-artigo")]
        public async Task<IActionResult> BuscarArtigo()
        {
            try
            {
                var artigo = await _artigoDomainService.ConsultarArtigo();
                return StatusCode(200, artigo);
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
        [HttpPut("atualizar-artigo/{id}")]
        public async Task<IActionResult> Atualizar(Guid id, ArtigoRequestDto request)
        {
            try
            {
                var artigo = await _artigoDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"Artigo {artigo.Titulo} editado.",

                    response = artigo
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

    }
}
