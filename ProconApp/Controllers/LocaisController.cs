using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Locais;
using ProconApp.Domain.Models.Dtos.Nivel;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocaisController : ControllerBase
    {
        private readonly ILocaisDomainService _locaisDomainService;
        //construtor para injeção de dependecia
        public LocaisController(ILocaisDomainService locaislDomainService)
        {
            _locaisDomainService = locaislDomainService;
        }
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(LocaisRequestDto dto)
        {
            try
            {
                var nivel = await _locaisDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = "Local cadastrardo",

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

        [HttpGet("consultar-local")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var locais = await _locaisDomainService.ConsultarLocaisOrdem();
                return StatusCode(200, locais);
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

        [HttpPut("atualizar-locais{id}")]
        public async Task<IActionResult> Atualizar(Guid id, LocaisRequestDto request)
        {
            try
            {
                var locais = await _locaisDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    mensagem = "Local Atualizado",

                    response = locais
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