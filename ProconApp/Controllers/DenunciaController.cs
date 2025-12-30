using FastReport.Data;
using FastReport.Export.PdfSimple;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DenunciaController : ControllerBase
    {
        private readonly IDenunciaDomainService _denunciaDomainService;
        private readonly IDenunciaHistoricoDomainService _denunciaHistoricoDomainService;
        private readonly IGrupoReclamadasDenunciaDomainService _grupoReclamadasDenunciaService;
        private readonly IGrupoReclamantesDenunciaDomainService _grupoReclamantesDenunciaService;
        private readonly IGrupoArtigoDenunciaDomainService _grupoArtigoDenunciaService;
        public DenunciaController(IDenunciaDomainService denunciaDomainService,
            IDenunciaHistoricoDomainService triagemHistoricoDomainService,
            IGrupoReclamadasDenunciaDomainService grupoReclamadasDenunciaRepository,
            IGrupoReclamantesDenunciaDomainService grupoReclamantesDenunciaRepository,
            IGrupoArtigoDenunciaDomainService grupoArtigoDenunciaService )
        {
            _denunciaDomainService = denunciaDomainService;
            _denunciaHistoricoDomainService = triagemHistoricoDomainService;
            _grupoReclamadasDenunciaService = grupoReclamadasDenunciaRepository;
            _grupoReclamantesDenunciaService = grupoReclamantesDenunciaRepository;
            _grupoArtigoDenunciaService = grupoArtigoDenunciaService;
        }
        [HttpPost("cadastrar-denuncia")]
        public async Task<IActionResult> CriarDenuncia(DenunciaRequestDto dto)
        {
            try
            {
                var denuncia = await _denunciaDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    mensagem = $"Denuncia {denuncia.Codigo}/{denuncia.AnoBase} cadastrada.",
                    Dados = denuncia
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
        [HttpGet("consultar-denuncias")]
        public async Task<IActionResult> ConsultarDenuncias()
        {
            try
            {
                var denuncia = await _denunciaDomainService.ConsultarDenuncia();

                return Ok(denuncia); // HTTP 200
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
        [HttpGet("consultar-denuncia-por-id/{id}")]
        public async Task<IActionResult> ConsultaDenunciaPorId(Guid id)
        {
            try
            {
                var tipoTriagem = await _denunciaDomainService.ConsultarPorId(id);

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
                    Mensagem = "Erro interno ao remover denuncai",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }

        [HttpGet("consultar-denuncia-paginacao")]
        public async Task<IActionResult> ConsultarDenuncia(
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
                var denunciasPaged = await _denunciaDomainService.ConsultarDenunciaComPaginacao(pageNumber, pageSize, searchTerm);

                return Ok(denunciasPaged);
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

        [HttpPut("atualizar-denuncia/{id}")]
        public async Task<IActionResult> AtualizarDenuncia(Guid id, DenunciaUpdateRequestDto request)
        {
            try
            {
                var denuncia = await _denunciaDomainService.AlterarDenuncia(id, request);
             
                return StatusCode(201, new
                {
                    mensagem = $"Denuncia {denuncia.Codigo}/{denuncia.AnoBase} Editada com sucesso.",
                    Dados = denuncia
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
        [HttpGet("export-pdf-denuncia")]
        public async Task<IActionResult> ExportPdfDenuncia(int codigo, string anoBase)
        {
            var pdfStream = await _denunciaDomainService.ObterRelatorioDenuncia(codigo, anoBase);

          
            return File(pdfStream.ToArray(), "application/pdf");
        }
        [HttpGet("consultar-historico/{id}")]
        public async Task<IActionResult> ConsultarHistorico(Guid id)
        {
            try
            {
                var denuncia = await _denunciaHistoricoDomainService.ConsultarDenunciaHistorico(id);

                return StatusCode(200, denuncia);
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
        [HttpPost("adicionar-reclamada-denuncia/{idDenuncia}/{idReclamada}")]
        public async Task<IActionResult> AdicionarReclamada(Guid idDenuncia, Guid idReclamada)
        {
            try
            {
                await _grupoReclamadasDenunciaService.AdicionarReclamadaDenunciaAsync(idDenuncia, idReclamada);

                return Ok(new
                {
                    mensagem = "Reclamada Adiconada com sucesso"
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

        [HttpDelete("remover-reclamada-denuncia/{idReclamada}/{idDenuncia}")]
        public async Task<IActionResult> RemoverReclamadaDenuncia(Guid idReclamada, Guid idDenuncia)
        {
            try
            {
                await _grupoReclamadasDenunciaService.RemoverReclamadaDenunciaAsync(idReclamada, idDenuncia);

                return Ok(new
                {
                    mensagem = "Reclamada removida com sucesso"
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

        [HttpPost("adicionar-reclamante-denuncia/{idDenuncia}/{idReclamante}")]
        public async Task<IActionResult> AdicionarReclamanteAtendimento(Guid idDenuncia, Guid idReclamante)
        {
            try
            {
                await _grupoReclamantesDenunciaService.AdicionarGrupoReclamantesDenunciaAsync(idDenuncia, idReclamante);

                return Ok(new
                {
                    mensagem = "Reclamante Adiconada com sucesso"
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
        [HttpDelete("remover-reclamante-denuncia/{idReclamante}/{idDenuncia}")]
        public async Task<IActionResult> RemoverReclamante(Guid idReclamante, Guid idDenuncia)
        {
            try
            {
                await _grupoReclamantesDenunciaService.RemoverGrupoReclamantesDenunciaAsync(idReclamante, idDenuncia);

                return Ok(new
                {
                    Mensagem = "Reclamante removido com sucesso"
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

        [HttpPost("adicionar-grupo-artigo-denuncia/{idAtendimento}/{idArtigo}")]
        public async Task<IActionResult> AdicionarGrupoArtigos(Guid idAtendimento, Guid idArtigo)
        {
            try
            {
                await _grupoArtigoDenunciaService.AdicionarArtigoDenunciaAsync(idAtendimento, idArtigo);

                return Ok(new
                {
                    mensagem = "Reclamante Adiconado"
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

        [HttpDelete("remover-grupo-artigo-denuncia/{idArtigo}/{idDenuncia}")]
        public async Task<IActionResult> RemoverArtigoDenuncia(Guid idArtigo, Guid idDenuncia)
        {
            try
            {
                var artigo = await _grupoArtigoDenunciaService.RemoverArtigoDenunciaAsync(idArtigo, idDenuncia);

                return Ok(new
                {
                    mensagem = $"Artigo removido com sucesso",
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
                    Mensagem = "Erro interno ao remover artigo",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
        [HttpGet("consultar-historico-denuncia/{id}")]
        public async Task<IActionResult> ConsultarHistoricoReclamacao(Guid id)
        {
            try
            {
                var atendimento = await _denunciaHistoricoDomainService.ConsultarDenunciaHistorico(id);

                return StatusCode(200, atendimento);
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

    }
}

