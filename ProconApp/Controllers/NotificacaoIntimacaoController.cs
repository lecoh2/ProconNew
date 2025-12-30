using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacaoIntimacaoController : ControllerBase
    {

        private readonly IReclamacaoDomainService _reclamacaoDomainService;
        private readonly INotificacaoIntimacaoDomainService _notificacaoIntimacaoDomainService;
        private readonly INotificacaoIntimacaoHistoricoDomainService _notificacaoIntimacaoHistoricoDomainService;

        public NotificacaoIntimacaoController(IReclamacaoDomainService reclamacaoDomainService,
            INotificacaoIntimacaoDomainService notificacaoIntimacaoDomainService,
            IGrupoReclamantesDomainService grupoReclamantesDomainService,
            INotificacaoIntimacaoHistoricoDomainService notificacaoIntimacaoHistoricoDomainService
            )
        {
            _reclamacaoDomainService = reclamacaoDomainService;
            _notificacaoIntimacaoDomainService = notificacaoIntimacaoDomainService;
            _notificacaoIntimacaoHistoricoDomainService = notificacaoIntimacaoHistoricoDomainService;
        }

        [HttpPost("cadastrar-notificacao-intimacao")]
        public async Task<IActionResult> CriarNotificacaoIntimacao(NotificacaoIntimacaoRequestDto dto)
        {
            try
            {
                var notificacaoResponse = await _notificacaoIntimacaoDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"Notificação/Intimação {notificacaoResponse.Codigo}/{notificacaoResponse.AnoBase} cadastrada.",
                    Dados = notificacaoResponse  // <--- nomeado para evitar que serializador use "usuario"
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

        [HttpGet("consultar-cadastrar-notificacao-intimacao/{codigo}/{anobase}")]
        public async Task<IActionResult> ConsultarCadastrarNotificacao(int codigo, string anobase)
        {
            try
            {
                var reclamacao = await _notificacaoIntimacaoDomainService.ConsultarNotificacaoIntimacao(codigo, anobase);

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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpGet("consultar-cadastrar-notificacao-intimacao")]
        public async Task<IActionResult> ConsultarNotificacaoIntimacao()
        {
            try
            {
                var reclamacao = await _notificacaoIntimacaoDomainService.ConsultarNotificacaoIntimacao();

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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }


        [HttpGet("export-pdf-notificao")]
        public async Task<IActionResult> ExportPdfNotificacao(int codigo, string anoBase)
        {
            var pdfStream = await _notificacaoIntimacaoDomainService.ObterRelatorioNotificao(codigo, anoBase);

            return File(pdfStream.ToArray(), "application/pdf");
        }
        [HttpGet("consultar-cadastrar-notificacao-intimacao-por-id/{id}")]
        public async Task<IActionResult> ConsultarNotificacaoIntimacaoPorId(Guid id)
        {
            try
            {
                var reclamacao = await _notificacaoIntimacaoDomainService.ConsultarNotificacaoIntimacao(id);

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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
        [HttpPut("atualizar-notificacao-intimacao/{id}")]
        public async Task<IActionResult> AtualizarNotificacaoIntimacao(Guid id, NotificacaoIntimacaoUpdateRequestDto request)
        {
            try
            {
                var notificacao = await _notificacaoIntimacaoDomainService.AlterarNotificacaoIntimacao(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"Numero {notificacao.NumeroProcesso} Editado com sucesso.",
                    Dados = notificacao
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
        [HttpGet("consultar-historico-notificaco-intimacao/{id}")]
        public async Task<IActionResult> ConsultarHistoricoReclamacao(Guid id)
        {
            try
            {
                var reclamacao = await _notificacaoIntimacaoHistoricoDomainService.ConsultarNotificacaoIntimacaoHistorico(id);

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

        [HttpGet("consultar-graficos-notificacao")]
        public async Task<IActionResult> ConsultarGraficoNotificacao()
        {
            var resultado = await _notificacaoIntimacaoDomainService.ConsultarGraficoNotificacao();
            return Ok(resultado);
        }
    }
}
