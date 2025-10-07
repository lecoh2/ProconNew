using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.AtendimentoStatus;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AtendimentoStatusController : ControllerBase
    {
        private readonly IAtendimentoStatusDomainService _atendimentoStatusDomainService;

        public AtendimentoStatusController(IAtendimentoStatusDomainService atendimentoStatusDomainService)
        {
            _atendimentoStatusDomainService = atendimentoStatusDomainService;
        }
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(AtendimentoStatusRequestDto dto)
        {
            try
            {
                var acordo = await _atendimentoStatusDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = "Atendimento Status cadastrado",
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

        [HttpGet("consultar-atendimento-status")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var acordo = await _atendimentoStatusDomainService.ConsultarAcordoOrdem();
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

        [HttpPut("atualizar-atendimento-status/{id}")]
        public async Task<IActionResult> Atualizar(Guid id, AtendimentoStatusRequestDto request)
        {
            try
            {
                var nivel = await _atendimentoStatusDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    mensagem = "Atendimento Status Atualizado",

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
