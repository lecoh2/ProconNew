using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcordosController : ControllerBase
    {
        private IAcordoDomainService _acordoslDomainService;
        //construtor para injeção de dependecia
        public AcordosController(IAcordoDomainService acorodosDomainService)
        {
            _acordoslDomainService = acorodosDomainService;
        }
    
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(AcordosRequestDto dto)
        {
            try
            {
                var acordo = await _acordoslDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = "Acordo cadastrado",
                    response = acordo
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new { mensagem = e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { mensagem = "Erro interno", detalhes = e.Message });
            }
        }

        [HttpGet("consultar-acordos")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var acordo = await _acordoslDomainService.ConsultarAcordoOrdem();
                return StatusCode(200, acordo);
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

        [HttpPut("atualizar-acordo/{id}")]
        public async Task<IActionResult> Atualizar(Guid id, AcordosRequestDto request)
        {
            try
            {
                var nivel = await _acordoslDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    Mensagem = "Acordo Atualizado",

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
