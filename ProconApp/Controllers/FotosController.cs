using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Fotos;

namespace ProconApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FotosController : ControllerBase
    {
        private readonly IFotosDomainServices _fotosDomainService;

        public FotosController(IFotosDomainServices fotosDomainService)
        {
            _fotosDomainService = fotosDomainService;
        }

        /// <summary>
        /// Faz upload de uma foto
        /// </summary>
        /// <param name="request">Arquivo enviado</param>
        /// <returns>URL do arquivo salvo</returns>
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile([FromForm] UploadFotoRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var fileUrl = await _fotosDomainService.SaveImageAsync(request.File);
                return Ok(new { FileUrl = fileUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Cadastra foto no banco
        /// </summary>
        [HttpPost("cadastrar-ou-atualizar")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CadastrarOuAtualizarFoto([FromForm] FotosRequestDto request, IFormFile file)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _fotosDomainService.CadastrarOuAtualizarFotoAsync(request, file);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }



    }
}
