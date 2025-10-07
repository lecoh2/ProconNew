using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Resultado;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultadoController : ControllerBase
    {
        private IResultadoDomainService _resultadoDomainService;
        //construtor para injeção de dependecia
        public ResultadoController(IResultadoDomainService resultadoDomainService)
        {
            _resultadoDomainService = resultadoDomainService;
        }
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(ResultadoRequestDto dto)
        {
            try
            {
                var nivel = await _resultadoDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    Mensagem = "Resultado cadastrardo",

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

        [HttpGet("consultar-resultado")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var resultado = await _resultadoDomainService.ConsultarResultadoOrdem();
                return StatusCode(200, resultado);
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

        //[HttpPut("atualizar-resultado{id}")]
        //public async Task<IActionResult> Atualizar(Guid id, ResultadoRequestDto request)
        //{
        //    try
        //    {
        //        var nivel = await _resultadoDomainService.Alterar(id, request);
        //        return StatusCode(201, new
        //        {
        //            Mensagem = "Resultado Atualizado",

        //            response = nivel
        //        });
        //    }
        //    catch (ApplicationException e)
        //    {
        //        //HTTP 400 (BAD REQUEST)
        //        return StatusCode(400, new { e.Message });
        //    }
        //    catch (Exception e)
        //    {
        //        //HTTP 500 (INTERNAL SERVER ERROR)
        //        return StatusCode(500, new { e.Message });
        //    }
        //}

    }
}