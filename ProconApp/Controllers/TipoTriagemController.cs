using Bogus;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.ErroPadrao;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoTriagemController : ControllerBase
    {
        private readonly ITipoTriagemDomainService _tipoTriagemDomainService;
        public TipoTriagemController(ITipoTriagemDomainService tipotriagemDomainService)
        {
            _tipoTriagemDomainService = tipotriagemDomainService;
        }
        [HttpPost("cadastrar-tipo-triagem")]
        public async Task<IActionResult> CriarTipoTriagem(TipoTriagemRequestDto dto)
        {
            try
            {
                var tipoTriagemResponse = await _tipoTriagemDomainService.Criar(dto);
                return StatusCode(201, new
                {
                   // Mensagem = "Tipo triagem cadastrado",
                    Mensagem = $"{tipoTriagemResponse.NomeTipoTriagem} cadastrado",

                    Dados = tipoTriagemResponse  // <--- nomeado para evitar que serializador use "usuario"
                });
            }
            catch (ApplicationException e)
            {
                return BadRequest(new ErroPadraoResponse
                {
                    Mensagem = e.Message,
                    Detalhes = e.InnerException?.Message
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new ErroPadraoResponse
                {
                    Mensagem = e.Message,
                    Detalhes = e.InnerException?.Message
                });
            }
        }
        [HttpGet("consultar-tipo-triagem")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var sexo = await _tipoTriagemDomainService.ConsultarTipoTriagem();
                //HTTP 200 (OK)
                return StatusCode(200, sexo);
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
        [HttpPut("atualizar/{id}")]
        public async Task<IActionResult> Atualizar(Guid id, TipoTriagemRequestDto request)
        {
            try
            {
                var tipoTriagem = await _tipoTriagemDomainService.Alterar(id, request);
                return StatusCode(201, new
                {
                    Mensagem = $"{tipoTriagem.NomeTipoTriagem} atualizada",

                    response = tipoTriagem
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

        [HttpGet("consultar-tipo-triagem-por-id/{id}")]
        public async Task<IActionResult> ConsultarPorPeriodo(Guid id)
        {
            try
            {
                var tipoTriagem = await _tipoTriagemDomainService.ConsultarPorId(id);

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
        [HttpPut("excluir/{id}")]
        public async Task<IActionResult> Excluir(Guid id)
        {
            try
            {
                var tipoTriagem = await _tipoTriagemDomainService.ExcluirTipoTriagemAsync(id);
                return StatusCode(201, new
                {
                   // Mensagem = $"{tipoTriagem.NomeTipoTriagem} excluida",

                    response = tipoTriagem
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
