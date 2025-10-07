using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoaController : ControllerBase
    {
        private readonly IPessoaDomainService _pessoaDomainService;
        private readonly IPessoaHistoricoDomainService _pessoaHistoricoDomainService;
        public PessoaController(IPessoaDomainService pessoaDomainService, IPessoaHistoricoDomainService pessoaHistoricoDomainService)
        {
            _pessoaDomainService = pessoaDomainService;
            _pessoaHistoricoDomainService = pessoaHistoricoDomainService;
        }
        [HttpPost("cadastrar-pessoa-fisica")]
        public async Task<IActionResult> CriarPessoaFisica(PessoaFisicaRequestDto dto)
        {
            try
            {
                var pessoa = await _pessoaDomainService.Criar(dto);
                return StatusCode(201, new
                {
                    Mensagem = $"Reclamante {pessoa.Nome} cadastrado(a) com sucesso!",
                    Dados = pessoa
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new { e.Message });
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
        [HttpGet("consultar-pessoas-fisica/{nome}")]
        public async Task<IActionResult> ConsultarPessoasFisica(string nome)
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaFisica(nome);
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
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
        [HttpGet("consultar-pessoas-fisica-por-id/{id}")]
        public async Task<IActionResult> ConsultarPessoasFisicaPorId(Guid id)
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaFisicaPorId(id);
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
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
        [HttpGet("consultar-pessoas-todas-fisica")]
        public async Task<IActionResult> ConsultarPessoasTodasFisica()
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaTodasFisica();
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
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

        [HttpGet("consultar-pessoas-todas-fisica-com-paginacao")]
        public async Task<IActionResult> ConsultarPessoasTodasFisicaComPaginacao(
      [FromQuery] int start = 0,
      [FromQuery] int length = 10,
      [FromQuery(Name = "search[value]")] string? searchValue = null,
      [FromQuery(Name = "order[0][column]")] int? orderColumn = null,
      [FromQuery(Name = "order[0][dir]")] string? orderDir = null
  )
        {
            try
            {
                int pageNumber = (start / length) + 1;
                int pageSize = length;

                string? sortColumn = orderColumn switch
                {
                    0 => "nome",
                    1 => "profissao",
                    2 => "cpf",
                    3 => "rg",
                    4 => "telefone",
                    _ => "nome"
                };

                var pessoasPaged = await _pessoaDomainService.ConsultarPessoaFisicaCompletaComPaginacaoAsync(
                    pageNumber, pageSize, searchValue, sortColumn, orderDir);

                return Ok(new
                {
                    draw = 0, // você pode passar o draw recebido do DataTables
                    recordsTotal = pessoasPaged.TotalCount,
                    recordsFiltered = pessoasPaged.TotalCount,
                    data = pessoasPaged.Items
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { e.Message });
            }
        }


        [HttpGet("consultar-pessoas-fisica-cpf-email-nome")]
        public async Task<IActionResult> ConsultaarPessoasFisicaCpfEmailNome(string? cpf, string? email, string? nome)
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaFisicaCpfEmailNome(cpf, email, nome);

                // HTTP 200 (OK) com os dados completos da pessoa
                return StatusCode(200, pessoa);
            }
            catch (ApplicationException e)
            {
                // HTTP 400 (BAD REQUEST)
                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                // HTTP 500 (INTERNAL SERVER ERROR)
                return StatusCode(500, new { e.Message });
            }
        }
        [HttpPost("cadastrar-pessoa-juridica")]
        public async Task<IActionResult> CriarPessoaJuridica(PessoaJuridicaRequestDto dto)
        {
            try
            {
                var pessoa = await _pessoaDomainService.CriarPessoaJuridica(dto);
                return StatusCode(201, new
                {
                    Mensagem = $"Empresa {pessoa.Nome} cadastrada com sucesso!",
                    Dados = pessoa
                });
            }
            catch (ApplicationException e)
            {
                return StatusCode(400, new { e.Message });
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
        [HttpGet("consultar-pessoas-Juridica/{nome}")]
        public async Task<IActionResult> ConsultarPessoasJuridica(string nome)
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaJuridica(nome);
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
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
        [HttpGet("consultar-pessoas-juridica-por-id/{id}")]
        public async Task<IActionResult> ConsultarPessoasJuridicaPorId(Guid id)
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaJuridicaPorId(id);
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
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
        [HttpGet("consultar-pessoas-todas-Juridica")]
        public async Task<IActionResult> ConsultarTodasPessoasJuridica()
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarTodasPessoaJuridica();
                //HTTP 200 (OK)
                return StatusCode(200, pessoa);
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

      
        [HttpGet("consultar-pessoas-todas-juridica-com-paginacao")]
        public async Task<IActionResult> ConsultarPessoasTodasJuridicaComPaginacao(
    [FromQuery] int start = 0,
    [FromQuery] int length = 10,
    [FromQuery(Name = "search[value]")] string? searchValue = null,
    [FromQuery(Name = "order[0][column]")] int? orderColumn = null,
    [FromQuery(Name = "order[0][dir]")] string? orderDir = null
)
        {
            try
            {
                int pageNumber = (start / length) + 1;
                int pageSize = length;

                // define a coluna de ordenação com base no índice enviado pelo DataTables
                string? sortColumn = orderColumn switch
                {
                    0 => "nome",
                    1 => "cnpj",
                    2 => "inscricaoEstadual",
                    3 => "inscricaoMunicipal",
                    4 => "telefone",
                    _ => "nome"
                };

                var pessoasPaged = await _pessoaDomainService.ConsultarPessoaJuridicaCompletaComPaginacaoAsync(
                    pageNumber, pageSize, searchValue, sortColumn, orderDir);

                return Ok(new
                {
                    draw = 0, // pode ser passado do DataTables se necessário
                    recordsTotal = pessoasPaged.TotalCount,
                    recordsFiltered = pessoasPaged.TotalCount,
                    data = pessoasPaged.Items
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { e.Message });
            }
        }

        

        [HttpPut("atualizar-pessoa-fisica/{id}")]
        public async Task<IActionResult> AtualizarPessoaFisica(Guid id, PessoaFisicaUpdateRequestDto request)
        {
            try
            {
                var pessoa = await _pessoaDomainService.AlterarPessoaFisica(id, request);
                return StatusCode(201, new
                {
                    mensagem = pessoa.Nome != null ? $"{pessoa.Nome} atualizada com sucesso."
            : "Triagem atualizada com sucesso.",
                    Dados = pessoa // <- aqui em vez de "response"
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
        [HttpPut("atualizar-pessoa-juridica/{id}")]
        public async Task<IActionResult> AtualizarPessoaJuridica(Guid id, PessoaJuridicaUpdateRequestDto request)
        {
            try
            {
                var pessoa = await _pessoaDomainService.AlterarPessoaJuridica(id, request);
                return StatusCode(201, new
                {
                    mensagem = pessoa.Nome != null ? $"{pessoa.Nome} atualizada com sucesso."
            : "Triagem atualizada com sucesso.",
                    Dados = pessoa // <- aqui em vez de "response"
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
        [HttpGet("consultar-pessoas-jurida-cnpj-email-nome")]
        public async Task<IActionResult> ConsultarPessoasJuridicaCnpjEmailNOme(string? cnpj, string? email, string? nome)
        {
            try
            {
                var pessoa = await _pessoaDomainService.ConsultarPessoaJuridicaCnpjEmailNome(cnpj, email, nome);

                // HTTP 200 (OK) com os dados completos da pessoa
                return StatusCode(200, pessoa);
            }
            catch (ApplicationException e)
            {
                // HTTP 400 (BAD REQUEST)
                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                // HTTP 500 (INTERNAL SERVER ERROR)
                return StatusCode(500, new { e.Message });
            }
        }
        [HttpGet("consultar-historico-pessoa-fisica/{id}")]
        public async Task<IActionResult> ConsultarHistoricoPessoaFisica(Guid id)
        {
            try
            {
                var pessoa = await _pessoaHistoricoDomainService.ConsultarPessoaHistorico(id);

                return StatusCode(200, pessoa);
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
        [HttpGet("consultar-historico-pessoa-juridica/{id}")]
        public async Task<IActionResult> ConsultarHistoricoPessoaJuridica(Guid id)
        {
            try
            {
                var pessoa = await _pessoaHistoricoDomainService.ConsultarPessoaJuridicaHistorico(id);

                return StatusCode(200, pessoa);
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

