using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;
using System.Threading.Tasks;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AudienciaController : ControllerBase
    {
        private readonly IAudienciaDomainService _audienciaDomainService;
        private readonly IReclamacaoDomainService _reclamacaoDomainService;
        private readonly IAtaAudienciaHistoricoDomainService _ataAudienciaHistoricoDomainService;
        public AudienciaController(IAudienciaDomainService audienciaDomainService,
            IReclamacaoDomainService reclamacaoDomainService, IAtaAudienciaHistoricoDomainService ataAudienciaHistoricoDomainService)
        {
            _audienciaDomainService = audienciaDomainService;
            _reclamacaoDomainService = reclamacaoDomainService;
            _ataAudienciaHistoricoDomainService = ataAudienciaHistoricoDomainService;
        }

        [HttpPost("cadastrar-audiencia")]
        public async Task<IActionResult> CriarAudiencia(AudienciaRequestDto dto)
        {
            try
            {
                var audiencia = await _audienciaDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"Audiência {audiencia.Codigo}/{audiencia.AnoBase} cadastrada.",
                    Dados = audiencia
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new { mensagem = e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    mensagem = e.Message,
                    detalhes = e.InnerException?.Message
                });
            }
        }

        [HttpGet("consultar-editar-audiencia/{id}")]
        public async Task<IActionResult> ConsultarEditarAudiencia(Guid id)
        {
            try
            {
                var audiencia = await _audienciaDomainService.ConsultarEditarAudiencia(id);

                return Ok(audiencia); // HTTP 200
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

        [HttpGet("consultar-editar-audienciapor-codigo-ano/{codigo}/{anoBAse}")]
        public async Task<IActionResult> ConsultarEditarAudiencia(int codigo, string anoBase)
        {
            try
            {
                var audiencia = await _audienciaDomainService.ConsultarEditarAudienciaCodigoAno(codigo, anoBase);

                return Ok(audiencia); // HTTP 200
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

        [HttpGet("consultar-audiencia-paginacao")]
        public async Task<IActionResult> ConsultarReclamacaoPaginacao(
       [FromQuery] int pageNumber = 1,
       [FromQuery] int pageSize = 10,
       [FromQuery] string? searchTerm = null)  // novo parâmetro opcional para pesquisa
        {
            try
            {
                // validação simples
                pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                pageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100); // limitar pageSize máximo, ex: 100

                // chama o serviço com o searchTerm
                var audienciaoPaged = await _audienciaDomainService.ConsultarAudienciaComPaginacao(pageNumber, pageSize, searchTerm);

                return Ok(audienciaoPaged);
            }
            catch (ApplicationException e)
            {
                return BadRequest(new { message = e.Message });
            }
            catch (InvalidOperationException e)
            {
                return NotFound(new { message = e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { message = "Erro interno no servidor.", detalhes = e.Message });
            }
        }

        [HttpPut("atualizar-audiencia/{id}")]
        public async Task<IActionResult> AtualizarAudiencia(Guid id, AudienciaUpdateRequestDto request)
        {
            try
            {
                var audiencia = await _audienciaDomainService.AlterarAudiencia(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"Audiência {audiencia.Codigo}/{audiencia.AnoBase} Editada com sucesso.",
                    Dados = audiencia
                });
            }
            catch (ApplicationException e)
            {
                Console.WriteLine("Erro no controller:");
                Console.WriteLine(e.Message);

                if (e.InnerException != null)
                    Console.WriteLine(e.InnerException.Message);

                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                //HTTP 500 (INTERNAL SERVER ERROR)
                return StatusCode(500, new { e.Message });
            }
        }
        [HttpGet("consultar-por-periodo{dtInicial}/{dtFinal}")]
        public async Task<IActionResult> ConsultarPorPeriodo(DateTime dtInicial, DateTime dtFinal)
        {
            try
            {
                var audiencia = await _audienciaDomainService.ConsultarAudienciasPorPerido(dtInicial, dtFinal);

                return Ok(audiencia); // HTTP 200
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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
        [HttpGet("consultar-cadastrar-audiencia/{codigo}/{anoBase}")]
        public async Task<IActionResult> ConsultarCadastrarAudiencia(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _audienciaDomainService.ConsultarReclamacaAudiencia(codigo, anoBase);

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
        [HttpGet("consultar-audiencia")]
        public async Task<IActionResult> ConsultarAudiencia()
        {
            try
            {
                var audiencias = await _audienciaDomainService.ConsultarAudiencia();
                return Ok(audiencias); // ✅ retorna array de objetos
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
                    Mensagem = "Erro interno ao consultar audiência",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
        [HttpGet("consultar-historico-audiencia/{id}")]
        public async Task<IActionResult> ConsultarHistoricoAudiencia(Guid id)
        {
            try
            {
                var reclamacao = await _ataAudienciaHistoricoDomainService.ConsultarAtaAudienciaHistorico(id);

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

        [HttpGet("export-pdf-audiencia")]
        public async Task<IActionResult> ExportPdfAudiencia(int codigo, string anoBase)
        {
            var pdfStream = await _audienciaDomainService.ObterRelatorioAudiencia(codigo, anoBase);

            return File(pdfStream.ToArray(), "application/pdf");
        }

        [HttpGet("consultar-audiencia-quantidade")]
        public async Task<IActionResult> GetQuantidadeAtendimentos(string? anoBase)
        {
            var resultado = await _audienciaDomainService.ConsultarQuantidadeAudiencia(anoBase);
            return Ok(resultado);
        }
        [HttpGet("consultar-cinco-ultimas-audiencia")]
        public async Task<IActionResult> ConsultarCincoUltimasAudiencias()
        {
            var resultado = await _audienciaDomainService.Consultar5UltimasAudiencia();
            return Ok(resultado);
        }

        [HttpGet("consultar-graficos-audiencia")]
        public async Task<IActionResult> ConsultarGraficAudiencia()
        {
            var resultado = await _audienciaDomainService.ConsultarGraficoAudiencia();
            return Ok(resultado);
        }

    }
}
