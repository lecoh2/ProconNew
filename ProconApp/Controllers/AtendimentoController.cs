using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AtendimentoController : ControllerBase
    {
        private readonly IAtendimentoDomainService _atendimentoDomainService;
        private readonly IGrupoReclamandasAtendimentoDomainService _grupoReclamadasAtendimentoDomainService;
        private readonly IGrupoReclamantesAtendimentoDomainService _grupoReclamantesAtendimentoDomainService;
        private readonly IGrupoRepresentanteAtendimentoFisicoDomainService _grupoRepresentanteFisicoDomainService;
        private readonly IGrupoRepresentanteAtendimentoJuridicoDomainService _grupoRepresentateJuridicoDomainService;
        private readonly IGrupoArtigoAtendimentoDomainService _grupoArtigoAtendimentoDomainService;
        private readonly IAtendimentoHistoricoDomainService _atendimentoHistoricoDomainService;
        private readonly IGrupoReclamantesAtendimentoPJDomainService _grupoReclamantesAtendimentoPJDomainService;
        public AtendimentoController(IAtendimentoDomainService atendimentoDomainService,
            IGrupoReclamandasAtendimentoDomainService grupoReclamandasAtendimentoDomainService,
            IGrupoReclamantesAtendimentoDomainService grupoReclamantesAtendimentoDomainService,
            IGrupoRepresentanteAtendimentoFisicoDomainService grupoRepresentanteAtedimentoFisicoDomainService,
            IGrupoRepresentanteAtendimentoJuridicoDomainService grupoRepresentateAtendimentoJuridicoDomainService,
            IGrupoArtigoAtendimentoDomainService grupoArtigoAtendimentoDomainService,
            IAtendimentoHistoricoDomainService atendimentoHistoricoDomainService,
            IGrupoReclamantesAtendimentoPJDomainService grupoReclamantesAtendimentoPJDomainService)
        {
            _atendimentoDomainService = atendimentoDomainService;
            _grupoReclamadasAtendimentoDomainService = grupoReclamandasAtendimentoDomainService;
            _grupoReclamantesAtendimentoDomainService = grupoReclamantesAtendimentoDomainService;
            _grupoRepresentanteFisicoDomainService = grupoRepresentanteAtedimentoFisicoDomainService;
            _grupoRepresentateJuridicoDomainService = grupoRepresentateAtendimentoJuridicoDomainService;
            _grupoArtigoAtendimentoDomainService = grupoArtigoAtendimentoDomainService;
            _atendimentoHistoricoDomainService = atendimentoHistoricoDomainService;
            _grupoReclamantesAtendimentoPJDomainService = grupoReclamantesAtendimentoPJDomainService;

        }
        [HttpPost("cadastrar-atendimento")]
        public async Task<IActionResult> CriarAtendimento(AtendimentoRequestDto dto)
        {
            try
            {
                var atendimentoResponse = await _atendimentoDomainService.Criar(dto);
                return StatusCode(201, new
                {

                    mensagem = $"Atendimento {atendimentoResponse.Codigo}/{atendimentoResponse.AnoBase} cadastrado.",
                    Dados = atendimentoResponse  // <--- nomeado para evitar que serializador use "usuario"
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
        [HttpPost("cadastrar-atendimento-pj")]
        public async Task<IActionResult> CriarAtendimentoPJ(AtendimentoRequestDto dto)
        {
            try
            {
                var atendimentoResponse = await _atendimentoDomainService.CriarPJ(dto);
                return StatusCode(201, new
                {

                    mensagem = $"Atendimento {atendimentoResponse.Codigo}/{atendimentoResponse.AnoBase} cadastrado.",
                    Dados = atendimentoResponse  // <--- nomeado para evitar que serializador use "usuario"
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
        [HttpGet("consultar-atendimento")]
        public async Task<IActionResult> ConsultarAtendimento()
        {
            try
            {
                var atendimentos = await _atendimentoDomainService.ConsultarAtendimento();

                return Ok(atendimentos); // HTTP 200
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

        [HttpGet("consultar-atendimento-quantidade")]
        public async Task<IActionResult> GetQuantidadeAtendimentos(string? anoBase)
        {
            var resultado = await _atendimentoDomainService.ConsultarQuantidadeAtendimentos(anoBase);
            return Ok(resultado);
        }
        [HttpGet("consultar-atendimento-por-id/{id}")]
        public async Task<IActionResult> ConsultarAtendimentoPorId(Guid id)
        {
            try
            {
                var atendimento = await _atendimentoDomainService.ConsultarAtendimentoPorId(id);

                return Ok(atendimento); // HTTP 200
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
        [HttpGet("consultar-atendimento-por-id-pj/{id}")]
        public async Task<IActionResult> ConsultarAtendimentoPjPorId(Guid id)
        {
            try
            {
                var atendimento = await _atendimentoDomainService.ConsultarAtendimentoPjPorId(id);

                return Ok(atendimento); // HTTP 200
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
        [HttpGet("consultar-atendimento-paginacao")]
        public async Task<IActionResult> ConsultarAtendimentoPaginacao(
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
                var atendimentoPaged = await _atendimentoDomainService.ConsultarAtendimentoComPaginacao(pageNumber, pageSize, searchTerm);

                return Ok(atendimentoPaged);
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

        [HttpGet("consultar-atendimento-paginacao-pj")]
        public async Task<IActionResult> ConsultarAtendimentoPJPaginacao(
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
                var atendimentoPaged = await _atendimentoDomainService.ConsultarAtendimentoPJComPaginacao(pageNumber, pageSize, searchTerm);

                return Ok(atendimentoPaged);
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

        //[HttpPost("adicionar-reclamada-atendimento")]
        //public async Task<IActionResult> AdicionarReclamadaATendimento(Guid idAtendimento, Guid idReclamada)
        //{
        //    try
        //    {
        //        await _grupoReclamadasAtendimentoDomainService.AdicionarReclamadaAtendimentoAsync(idAtendimento, idReclamada);

        //        return Ok(new
        //        {
        //            Mensagem = "Reclamada Adiconada com sucesso"
        //        });
        //    }
        //    catch (ApplicationException e)
        //    {
        //        return StatusCode(400, new
        //        {
        //            Mensagem = e.Message,
        //            Detalhes = e.InnerException?.Message
        //        });
        //    }
        //    catch (Exception e)
        //    {
        //        return StatusCode(500, new
        //        {
        //            Mensagem = "Erro interno ao remover reclamada",
        //            Detalhes = e.Message,
        //            Inner = e.InnerException?.Message
        //        });
        //    }
        //}
        [HttpDelete("remover-reclamada-atendimento/{idReclamada}/{idAtendimento}")]
        public async Task<IActionResult> RemoverReclamada(Guid idReclamada, Guid idAtendimento)
        {
            try
            {
                await _grupoReclamadasAtendimentoDomainService.RemoverReclamadaAtendimentoAsync(idReclamada, idAtendimento);

                return Ok(new
                {
                    Mensagem = "Reclamada removida com sucesso"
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

        [HttpPost("adicionar-reclamante-atendimento/{idAtendimento}/{idReclamante}")]
        public async Task<IActionResult> AdicionarReclamanteAtendimento(Guid idAtendimento, Guid idReclamante)
        {
            try
            {
                await _grupoReclamantesAtendimentoDomainService.AdicionarGrupoReclamantesAtendimentoAsync(idAtendimento, idReclamante);

                return Ok(new
                {
                    Mensagem = "Reclamante Adiconada com sucesso"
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
        [HttpPost("adicionar-reclamante-atendimento-pj/{idAtendimento}/{idReclamante}")]
        public async Task<IActionResult> AdicionarReclamanteAtendimentoPj(Guid idAtendimento, Guid idReclamante)
        {
            try
            {
                await _grupoReclamantesAtendimentoPJDomainService.AdicionarGrupoReclamantesAtendimentoPJAsync(idAtendimento, idReclamante);

                return Ok(new
                {
                    Mensagem = "Reclamante Adiconada com sucesso"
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
        [HttpDelete("remover-reclamante-atendimento/{idReclamante}/{idAtendimento}")]
        public async Task<IActionResult> RemoverReclamante(Guid idReclamante, Guid idAtendimento)
        {
            try
            {
                await _grupoReclamantesAtendimentoDomainService.RemoverGrupoReclamantesAtendimentoAsync(idReclamante, idAtendimento);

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
        [HttpDelete("remover-reclamante-atendimento-pj/{idReclamante}/{idAtendimento}")]
        public async Task<IActionResult> RemoverReclamantePJ(Guid idReclamante, Guid idAtendimento)
        {
            try
            {
                await _grupoReclamantesAtendimentoPJDomainService.RemoverGrupoReclamantesAtendimentoPJAsync(idReclamante, idAtendimento);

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
        [HttpGet("consultar-editar-atendiemtno")]
        public async Task<IActionResult> ConsultarEditarAtendimento(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _atendimentoDomainService.ConsultarEditarAtendimento(codigo, anoBase);

                return Ok(reclamacao); // HTTP 200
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
                    Mensagem = "Erro interno ao fazer a consulta",
                    Detalhes = e.Message,
                    Inner = e.InnerException?.Message
                });
            }
        }
        [HttpGet("consultar-atendiemento-por-periodo{dtInicial}/{dtFinal}")]
        public async Task<IActionResult> ConsultarPorPeriodo(DateTime dtInicial, DateTime dtFinal)
        {
            try
            {
                var audiencia = await _atendimentoDomainService.ConsultarAtendimentoPorPerido(dtInicial, dtFinal);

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
        [HttpDelete("remover-reclamante-representante-fisico/{idReclamante}/{idAtendiemnto}")]
        public async Task<IActionResult> RemoverReclamanteRepresententeJuridico(Guid idReclamante, Guid idAtendiemnto)
        {
            try
            {
                var representanteFisico = await _grupoRepresentanteFisicoDomainService.RemoverRepresentanteReclamantesFisicoAsync(idReclamante, idAtendiemnto);

                return Ok(new
                {
                    mensagem = $"Representante {representanteFisico} removido com sucesso",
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

        [HttpPost("adicionar-reclamada-atendimento/{idAtendimento}/{idReclamada}")]
        public async Task<IActionResult> AdicionarReclamada(Guid idAtendimento, Guid idReclamada)
        {
            try
            {
                await _grupoReclamadasAtendimentoDomainService.AdicionarReclamadaAtendimentoAsync(idAtendimento, idReclamada);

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
        //verificar se precisa remover
        [HttpPost("adicionar-reclamantes/{idAtendimento}/{idReclamante}")]
        public async Task<IActionResult> AdicionarReclamantes(Guid idAtendimento, Guid idReclamante)
        {
            try
            {
                await _grupoReclamantesAtendimentoDomainService.AdicionarGrupoReclamantesAtendimentoAsync(idAtendimento, idReclamante);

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

        [HttpDelete("remover-representante-atendimento-juridico/{idReclamada}/{idAtendimento}")]
        public async Task<IActionResult> RemoverRepresentanteAtendiemntoJuridico(Guid idReclamada, Guid idAtendimento)
        {
            try
            {
                var reclamante = await _grupoRepresentateJuridicoDomainService.RemoverGrupoRepresentanteReclamantesJuridicoAsync(idReclamada, idAtendimento);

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

        [HttpPost("adicionar-grupo-representante-atendimento-fisico/{idReclamante}/{idAtendimento}")]
        public async Task<IActionResult> AdicionarGrupoRepresentanteAtendimentoFisico(Guid idReclamante, Guid idAtendimento)
        {
            try
            {
                await _grupoRepresentanteFisicoDomainService.AdicionarRepresentanteAtendimentoFisicoAsync(idReclamante, idAtendimento);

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
        [HttpPost("adicionar-grupo-representante-atendimento-juridico/{idAtendimento}/{idReclamada}")]
        public async Task<IActionResult> AdicionarGrupoRepresentanteAtendimentoJuridico(Guid idAtendimento, Guid idReclamada)
        {
            try
            {
                await _grupoRepresentateJuridicoDomainService.AdicionarGrupoRepresentanteAtendimentoJuridicoAsync(idAtendimento, idReclamada);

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
        [HttpPost("adicionar-grupo-artigo-atendimento/{idAtendimento}/{idArtigo}")]
        public async Task<IActionResult> AdicionarGrupoArtigos(Guid idAtendimento, Guid idArtigo)
        {
            try
            {
                await _grupoArtigoAtendimentoDomainService.AdicionarArtigoAtendimentoAsync(idAtendimento, idArtigo);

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

        [HttpDelete("remover-grupo-artigo-atendimento/{idArtigo}/{idAtendimento}")]
        public async Task<IActionResult> RemoverArtigoAtendiemnto(Guid idArtigo, Guid idAtendimento)
        {
            try
            {
                var artigo = await _grupoArtigoAtendimentoDomainService.RemoverArtigoAtendiemntoAsync(idArtigo, idAtendimento);

                return Ok(new
                {
                    mensagem = $"Artigo {artigo} removido com sucesso",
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
        [HttpGet("consultar-historico-Atendimento/{id}")]
        public async Task<IActionResult> ConsultarHistoricoReclamacao(Guid id)
        {
            try
            {
                var atendimento = await _atendimentoHistoricoDomainService.ConsultarAtendimentoHistorico(id);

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

        [HttpGet("consultar-cadastrar-reclamacao/{codigo}/{anoBase}")]
        public async Task<IActionResult> ConsultarCadastrarAudiencia(int codigo, string anoBase)
        {
            try
            {
                var atendimento = await _atendimentoDomainService.ConsultarReclamacaAtendimento(codigo, anoBase);

                return Ok(atendimento); // HTTP 200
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
        [HttpGet("consultar-grupo-Atendimento/{idAtendimento}")]
        public async Task<IActionResult> ConsultarGrupoAtendimentoReclamacao(Guid idAtendimento)
        {
            {
                try
                {
                    var atendimento = await _atendimentoDomainService.ConsultarGrupoAtendimentoReclamacao(idAtendimento);

                    return Ok(atendimento); // HTTP 200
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


        }
        [HttpPut("atualizar-atendimento/{id}")]
        public async Task<IActionResult> AtualizarAtendimento(Guid id, AtendimentoUpdateRequestDto request)
        {
            try
            {
                var atendimento = await _atendimentoDomainService.AlterarAtendimento(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"Atendimento {atendimento.Codigo}/{atendimento.AnoBase} Editado com sucesso.",
                    Dados = atendimento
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
        [HttpPut("atualizar-atendimento-pj/{id}")]
        public async Task<IActionResult> AtualizarAtendimentoPj(Guid id, AtendimentoUpdateRequestDto request)
        {
            try
            {
                var atendimento = await _atendimentoDomainService.AlterarAtendimentoPJ(id, request);
                return StatusCode(201, new
                {
                    mensagem = $"Atendimento {atendimento.Codigo}/{atendimento.AnoBase} Editado com sucesso.",
                    Dados = atendimento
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


        [HttpGet("consultar-graficos-atendimento")]
        public async Task<IActionResult> ConsultarGraficoAtendimento()
        {
            var resultado = await _atendimentoDomainService.ConsultarGraficAtendimento();
            return Ok(resultado);
        }

        [HttpGet("consultar-cinco-ultimas-atendimentos")]
        public async Task<IActionResult> ConsultarCincoUltimasAtendimentos()
        {
            var resultado = await _atendimentoDomainService.Consultar5UltimosAtendimento();
            return Ok(resultado);
        }

        [HttpGet("export-pdf-atendimento")]
        public async Task<IActionResult> ExportPdfAtendimento(int codigo, string anoBase)
        {
            var pdfStream = await _atendimentoDomainService.ObterRelatorioAtendimento(codigo, anoBase);

            return File(pdfStream.ToArray(), "application/pdf");
        }
        [HttpGet("export-pdf-atendimento-pj")]
        public async Task<IActionResult> ExportPdfAtendimentoPJ(int codigo, string anoBase)
        {
            var pdfStream = await _atendimentoDomainService.ObterRelatorioAtendimentoPJ(codigo, anoBase);

            return File(pdfStream.ToArray(), "application/pdf");
        }

    }
}


