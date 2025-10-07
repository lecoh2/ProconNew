using ProconApp.Domain.Contracts.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Models.Dtos;
using ProconApp.Domain.Services;
using ProconApp.Infra.Data.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Dtos.Sexo;
namespace ProconApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SexoController : ControllerBase
    {

        private readonly ISexoDomainService _sexoDomainService;

        //construtor para injeção de dependência
        public SexoController(ISexoDomainService sexoDomainService)
        {

            _sexoDomainService = sexoDomainService;
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> Criar(SexoRequestDto request)
        {
            try
            {
                var result = await _sexoDomainService.Criar(request);



                //HTTP 201 (CREATED)

                //var sexo = new Sexo
                //{
                //    IdSexo = Guid.NewGuid(),
                //    NomeSexo = model.NomeSexo
                //};
                //_sexoDomainService.CadastrarSexo(sexo);

                //await _unitOfWork.BeginTransactionAsync();
                //await _unitOfWork.SexoRepository.AddAsync(sexo);
                //await _unitOfWork.CommitAsync();

                return StatusCode(201, new
                {
                    Mensagem = "Sexo cadastrado com sucesso",
                    response = result
                });
            }
            catch (ApplicationException e)
            {

                return StatusCode(400, new { e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { e.Message });
            }
        }        
        [HttpGet("consultar-sexo")]
        public async Task<IActionResult> BuscarTodos()
        {
            try
            {
                var sexo = await _sexoDomainService.ConsultarSexo();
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

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(Guid id, SexoRequestDto request)
        {
            try
            {
                var response = await _sexoDomainService.Alterar(id, request);
                return StatusCode(200, response);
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