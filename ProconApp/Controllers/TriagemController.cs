using FastReport.Data;
using FastReport.Export.PdfSimple;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TriagemController : ControllerBase
    {
        private readonly ITriagemDomainService _triagemDomainService;
        private readonly ITriagemHistoricoDomainService _triagemHistoricoDomainService;
        public TriagemController(ITriagemDomainService triagemDomainService, ITriagemHistoricoDomainService triagemHistoricoDomainService)
        {
            _triagemDomainService = triagemDomainService;
            _triagemHistoricoDomainService = triagemHistoricoDomainService;
        }
        [HttpPost("cadastrar-triagem")]
        public async Task<IActionResult> CriarTriagem(TriagemRequestDto dto)
        {
            try
            {
                var triagem = await _triagemDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    Mensagem = $"Triagem {triagem.ControleTriagem.Codigo}/{triagem.ControleTriagem.AnoBase} cadastrada.",
                    Dados = triagem
                });
            }
            catch (ApplicationException e)
            {
                return BadRequest(new { e.Message });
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
        [HttpGet("consultar-triagens")]
        public async Task<IActionResult> ConsultarTriagens()
        {
            try
            {
                var triagem = await _triagemDomainService.ConsultarTriagem();
                //HTTP 200 (OK)
                return StatusCode(200, triagem);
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
        [HttpGet("consultar-triagem-por-id/{id}")]
        public async Task<IActionResult> ConsultaTriagemPorId(Guid id)
        {
            try
            {
                var tipoTriagem = await _triagemDomainService.ConsultarPorId(id);

                return StatusCode(200, tipoTriagem);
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
        [HttpPut("atualizar-triagem/{id}")]
        public async Task<IActionResult> AtualizarTriagem(Guid id, TriagemUpdateRequestDto request)
        {
            try
            {
                var triagem = await _triagemDomainService.AlterarTriagem(id, request);
                //return StatusCode(201, new
                //{
                //    Mensagem = triagem.Codigo != null ? $"{triagem.Codigo}/{triagem.AnoBase} atualizado com sucesso."
                //            : "Triagem atualizada com sucesso.",
                //    response = triagem
                //});
                return StatusCode(201, new
                {
                    mensagem = $"Triagem {triagem.Codigo}/{triagem.AnoBase} Editada com sucesso.",
                    Dados = triagem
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
        [HttpGet("export-pdf-triagem")]
        public async Task<IActionResult> ExportPdfVisitaEncerrada(int codigo, string anoBase)
        {
            var pdfStream = await _triagemDomainService.ObterRelatorioTriagem(codigo, anoBase);

          
            return File(pdfStream.ToArray(), "application/pdf");
        }

        [HttpGet("consultar-historico/{id}")]
        public async Task<IActionResult> ConsultarHistorico(Guid id)
        {
            try
            {
                var tipoTriagem = await _triagemHistoricoDomainService.ConsultarTriagemHistorico(id);

                return StatusCode(200, tipoTriagem);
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

    }
}

