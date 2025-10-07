using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NivelController : ControllerBase
    {
        private INivelDomainService _nivelDomainService;
        //construtor para injeção de dependecia
        public NivelController(INivelDomainService nivelDomainService)
        {
            _nivelDomainService = nivelDomainService;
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

    }
}

