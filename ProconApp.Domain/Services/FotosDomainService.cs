using AutoMapper;
using Microsoft.AspNetCore.Http;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Fotos;
using ProconApp.Domain.Models.Entities;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class FotosDomainService : IFotosDomainServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly string _basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        public FotosDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(string fileName, string relativeUrl)> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ApplicationException("Nenhum arquivo enviado.");

            if (!Directory.Exists(_basePath))
                Directory.CreateDirectory(_basePath);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(_basePath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativeUrl = $"/uploads/{fileName}";
            return (fileName, relativeUrl);
        }

        /// <summary>
        /// Cadastra ou atualiza a foto de um usuário.
        /// </summary>
        public async Task<FotosResponseDto> CadastrarOuAtualizarFotoAsync(FotosRequestDto request, IFormFile file)
        {
            if (request == null || request.IdUsuario == Guid.Empty)
                throw new ApplicationException("ID do usuário é obrigatório.");

            if (file == null || file.Length == 0)
                throw new ApplicationException("O arquivo da foto é obrigatório.");

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // 1️⃣ Busca a foto do usuário pelo IdUsuario
                var fotoAtual = await _unitOfWork.FotosRepository.GetFotoPorUsuarioAsync(request.IdUsuario);

                // 2️⃣ Se houver foto existente, deleta o arquivo antigo
                if (fotoAtual != null && !string.IsNullOrEmpty(fotoAtual.FotoNome))
                {
                    var caminhoAntigo = Path.Combine(_basePath, fotoAtual.FotoNome);
                    if (File.Exists(caminhoAntigo))
                        File.Delete(caminhoAntigo);
                }

                // 3️⃣ Salva o novo arquivo no servidor
                var (fileName, relativeUrl) = await SaveImageAsync(file);

                // 4️⃣ Se não havia foto, cria uma nova entidade; senão, atualiza a existente
                if (fotoAtual == null)
                {
                    fotoAtual = new Fotos
                    {
                        IdFoto = Guid.NewGuid(),
                        IdUsuario = request.IdUsuario,
                        FotoNome = fileName,
                        FileUrl = relativeUrl,
                        DataCadastro = DateTime.Now
                    };
                    await _unitOfWork.FotosRepository.AddAsync(fotoAtual);
                }
                else
                {
                    // Atualiza dados existentes
                    fotoAtual.FotoNome = fileName;
                    fotoAtual.FileUrl = relativeUrl;
                    fotoAtual.DataAtualizacao = DateTime.Now; // Nova propriedade para controlar atualização
                    await _unitOfWork.FotosRepository.UpdateAsync(fotoAtual);
                }

                // 5️⃣ Salva as alterações
                await _unitOfWork.CommitAsync();

                // 6️⃣ Retorna DTO de resposta
                var response = _mapper.Map<FotosResponseDto>(fotoAtual);
                response.FileUrl = relativeUrl;
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
    }
