using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaAdminController : ControllerBase
    {
        private readonly IPaAdimDomainService _paAdminDomainService;
        private readonly IPaAdminHistoricoDomainService _paAdminHistoricoDomainService;
        
        public PaAdminController(IPaAdimDomainService paAdminDomainService, IPaAdminHistoricoDomainService paAdminHistoricoDomainService)
        {
            _paAdminDomainService = paAdminDomainService;
            _paAdminHistoricoDomainService = paAdminHistoricoDomainService;
        }
        [HttpPost("cadastrar-PaAdmin")]
        public async Task<IActionResult> CriarPaAdmin(PaAdminRequestDto dto)
        {
            try
            {
                var paAdminResponse = await _paAdminDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"PA {paAdminResponse.PaNumero}/{paAdminResponse.Ano} cadastrado.",
                    Dados = paAdminResponse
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

        [HttpGet("consultar-PaAdmin")]
        public async Task<IActionResult> ConsultarPaAdmin()
        {
            try
            {
                var pa = await _paAdminDomainService.ConsultarPaAdmin();

                return Ok(pa); // HTTP 200
            }
            catch (ApplicationException e)
            {
                return BadRequest(new { message = e.Message }); // HTTP 400
            }
            catch (Exception e)
            {
                return StatusCode(500, new { message = "Erro interno no servidor.", detalhes = e.Message }); // HTTP 500
            }
        }
        [HttpPut("atualizar-paadmin/{id}")]
        public async Task<IActionResult> AtualizarPaAdmin(Guid id, PaAdminUpdateRequestDto request)
        {
            try
            {
                var paAdmin = await _paAdminDomainService.AlterarPaAdmin(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"PAAdmin {paAdmin.PaNumero}/{paAdmin.Ano} Editada com sucesso.",
                    Dados = paAdmin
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
        [HttpGet("consultar-historico-paadmin/{id}")]
        public async Task<IActionResult> ConsultarHistoricoReclamacao(Guid id)
        {
            try
            {
                var reclamacao = await _paAdminHistoricoDomainService.ConsultarPaAdminHistorico(id);

                return StatusCode(200, reclamacao);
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
                    Mensagem = "Erro interno ao consultar historico",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpGet("consultar-cadastrar-pa/{codigo}/{anoBase}")]
        public async Task<IActionResult> ConsultarCadastrarPa(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _paAdminDomainService.ConsultarReclamacaPa(codigo, anoBase);

                return Ok(reclamacao); // HTTP 200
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
                    Mensagem = "Erro interno ao consultar reclamacao",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpGet("consultar-pa-por-id/{id}")]
        public async Task<IActionResult> ConsultarPaPorId(Guid id)
        {
            try
            {
                var paAdmin = await _paAdminDomainService.ConsultarPaAdmin(id);

                return Ok(paAdmin); // HTTP 200
            }
            catch (ApplicationException e)
            {
                return BadRequest(new { message = e.Message }); // HTTP 400
            }
            catch (Exception e)
            {
                return StatusCode(500, new { message = "Erro interno no servidor.", detalhes = e.Message }); // HTTP 500
            }
        }
        [HttpGet("consultar-graficos-barra-pa")]
        public async Task<IActionResult> ConsultarGraficoBarraReclamacao()
        {
            var resultado = await _paAdminDomainService.ConsultarGraficoBarraPa();
            return Ok(resultado);
        }
    }
}
