using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReclamacaoController : ControllerBase
    {
        private readonly IReclamacaoDomainService _reclamacaoDomainService;
        private readonly IGrupoReclamandasDomainService _grupoReclamadasDomainService;
        private readonly IGrupoReclamantesDomainService _grupoReclamantesDomainsService;
        private readonly IReclamacaoHistoricoDomainService _reclamacaoHistoricoDomainService;
        public ReclamacaoController(IReclamacaoDomainService reclamacaoDomainService,
            IGrupoReclamandasDomainService grupoReclamandasDomainService,
            IGrupoReclamantesDomainService grupoReclamantesDomainService,
            IReclamacaoHistoricoDomainService reclamacaoHistoricoDomainService)
        {
            _reclamacaoDomainService = reclamacaoDomainService;
            _grupoReclamadasDomainService = grupoReclamandasDomainService;
            _grupoReclamantesDomainsService = grupoReclamantesDomainService;
            _reclamacaoHistoricoDomainService = reclamacaoHistoricoDomainService;
        }
        [HttpPost("cadastrar-reclamacao")]
        public async Task<IActionResult> CriarReclamacao(ReclamacaoRequestDto dto)
        {
            try
            {
                var reclamacaoResponse = await _reclamacaoDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"Reclamação {reclamacaoResponse.Codigo}/{reclamacaoResponse.AnoBase} cadastrada.",
                    Dados = reclamacaoResponse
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
        [HttpGet("consultar-reclamacao")]
        public async Task<IActionResult> ConsultarReclamacao()
        {
            try
            {
                var reclamacoes = await _reclamacaoDomainService.ConsultarReclamacao();

                return Ok(reclamacoes); // HTTP 200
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

        //[HttpGet("consultar-reclamacao-paginacao")]
        //public async Task<IActionResult> ConsultarReclamacaoComPaginacao([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        //{
        //    try
        //    {
        //        pageNumber = pageNumber <= 0 ? 1 : pageNumber;
        //        pageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100);

        //        var reclamacaoPaged = await _reclamacaoDomainService.ConsultarReclamacaoComPaginacao(pageNumber, pageSize);

        //        Response.Headers.Add("X-Total-Count", reclamacaoPaged.TotalCount.ToString());
        //        Response.Headers.Add("X-Total-Pages", reclamacaoPaged.TotalPages.ToString());

        //        return Ok(reclamacaoPaged);
        //    }
        //    catch (ApplicationException e)
        //    {
        //        return BadRequest(new { message = e.Message });
        //    }
        //    catch (InvalidOperationException e)
        //    {
        //        return NotFound(new { message = e.Message });
        //    }
        //    catch (Exception e)
        //    {
        //        return StatusCode(500, new { message = "Erro interno no servidor.", detalhes = e.Message });
        //    }
        //}

        [HttpGet("consultar-reclamacao-paginacao")]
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
                var reclamacaoPaged = await _reclamacaoDomainService.ConsultarReclamacaoComPaginacao(pageNumber, pageSize, searchTerm);

                return Ok(reclamacaoPaged);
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

        [HttpGet("consultar-reclamacao-por-id/{id}")]
        public async Task<IActionResult> ConsultarReclamacao(Guid id)
        {
            try
            {
                var reclamacoes = await _reclamacaoDomainService.ConsultarReclamacao(id);

                return Ok(reclamacoes); // HTTP 200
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
        [HttpGet("export-pdf-reclamacao")]
        public async Task<IActionResult> ExportPdfReclamacao(int codigo, string anoBase)
        {
            var pdfStream = await _reclamacaoDomainService.ObterRelatorioReclamacao(codigo, anoBase);

            return File(pdfStream.ToArray(), "application/pdf");
        }
        [HttpGet("horarios-disponiveis")]
        public async Task<IActionResult> GetHorariosDisponiveis([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            try
            {
                var horarios = await _reclamacaoDomainService.ConsultarHorariosDisponiveisAsync(dataInicio, dataFim);
                return Ok(horarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao consultar horários disponíveis: {ex.Message}");
            }
        }

        [HttpPut("atualizar-reclamacao/{id}")]
        public async Task<IActionResult> AtualizarReclamacao(Guid id, ReclamacaoUpdateRequestDto request)
        {
            try
            {
                var reclamacao = await _reclamacaoDomainService.AlterarReclamacao(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"Reclamação {reclamacao.Codigo}/{reclamacao.AnoBase} Editada com sucesso.",
                    Dados = reclamacao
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
       
        [HttpDelete("remover-reclamada/{idReclamada}/{idReclamacao}")]
        public async Task<IActionResult> RemoverReclamada(Guid idReclamada, Guid idReclamacao)
        {
            try
            {
                await _grupoReclamadasDomainService.RemoverReclamadaAsync(idReclamada, idReclamacao );

                return Ok(new
                {
                    mensagem = "Reclamada removida com sucesso"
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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }

        }
        [HttpDelete("remover-reclamante/{idReclamante}/{idReclamacao}")]
        public async Task<IActionResult> RemoverReclamante(Guid idReclamante, Guid idReclamacao)
        {
            try
            {
                var reclamante = await _grupoReclamantesDomainsService.RemoverReclamantesAsync(idReclamante, idReclamacao);

                return Ok(new
                {
                    mensagem = $"Reclamante {reclamante} removido com sucesso",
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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpPost("adicionar-reclamada/{idReclamacao}/{idReclamada}")]
        public async Task<IActionResult> AdicionarReclamada(Guid idReclamacao, Guid idReclamada)
        {
            try
            {
                await _grupoReclamadasDomainService.AdicionarReclamadaAsync(idReclamacao, idReclamada);

                return Ok(new
                {
                    Mensagem = "Reclamada Adiconada com sucesso"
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
                    Mensagem = "Erro interno ao remover reclamada",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
        [HttpPost("adicionar-reclamantes/{idReclamacao}/{idReclamante}")]
        public async Task<IActionResult> AdicionarReclamantes(Guid idReclamacao, Guid idReclamante)
        {
            try
            {
                await _grupoReclamantesDomainsService.AdicionarReclamanteAsync(idReclamacao, idReclamante);

                return Ok(new
                {
                    Mensagem = "Reclamante Adiconado"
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
        [HttpGet("consultar-editar-reclamacao")]
        public async Task<IActionResult> ConsultarEditarReclamacao(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _reclamacaoDomainService.ConsultarEditarReclamacao(codigo, anoBase);

                return Ok(reclamacao); // HTTP 200
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new
                {
                    ensagem = e.Message,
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
        [HttpGet("consultar-historico-reclamacao/{id}")]
        public async Task<IActionResult> ConsultarHistoricoReclamacao(Guid id)
        {
            try
            {
                var reclamacao = await _reclamacaoHistoricoDomainService.ConsultarReclamacaoHistorico(id);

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

        [HttpGet("consultar-reclamacao-quantidade")]
        public async Task<IActionResult> GetQuantidadeReclamacao(string? anoBase)
        {
            var resultado = await _reclamacaoDomainService.ConsultarQuantidadeReclamacao(anoBase);
            return Ok(resultado);
        }
        [HttpGet("consultar-graficos-barra-reclamacao")]
        public async Task<IActionResult> ConsultarGraficoBarraReclamacao()
        {
            var resultado = await _reclamacaoDomainService.ConsultarGraficoBarraReclamacao();
            return Ok(resultado);
        }
        [HttpGet("consultar-cinco-ultimas-reclamacoes")]
        public async Task<IActionResult> ConsultarCincoUltimasReclamacoes()
        {
            var resultado = await _reclamacaoDomainService.Consultar5UltimasReclamacoes();
            return Ok(resultado);
        }

    }
}


