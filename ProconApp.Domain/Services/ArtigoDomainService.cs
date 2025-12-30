using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Services
{
    public class ArtigoDomainService : IArtigoDomainService
    {
        //private readonly INivelRepository _nivelRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        //construtor para injeção de dependência
        //(inicializar a interface do repositório)
        //public NivelDomainService
        //(INivelRepository nivelRepository, IMapper mapper)
        //{
        //    _nivelRepository = nivelRepository;
        //    _mapper = mapper;
        //}
        public ArtigoDomainService
       (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ArtigoResponseDto> Criar(ArtigoRequestDto resquest)
        {
            await _unitOfWork.BeginTransactionAsync();

            #region Verificar se já existe um artigo
            var artigoExistente = await _unitOfWork.ArtigoRepository.ArtigoInUse(resquest.Titulo);
            if (artigoExistente != null)
            {
                throw new ApplicationException("O artigo já está em uso. Por favor, tente outro.");
            }
            #endregion

            try
            {
                #region Preencher id e mapear entidade
                var artigo = _mapper.Map<Artigo>(resquest);
                artigo.IdArtigo = Guid.NewGuid();

                // ✅ Substituir barras por pipes no subtítulo
                if (!string.IsNullOrWhiteSpace(artigo.SubTitulo))
                {
                    artigo.SubTitulo = artigo.SubTitulo.Replace("/", "|");
                }
                #endregion

                #region Salvar
                await _unitOfWork.ArtigoRepository.AddAsync(artigo);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<ArtigoResponseDto>(artigo);
                return response;
                #endregion
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<List<ArtigoResponseDto>> ConsultarArtigoOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var artigo = await _unitOfWork.ArtigoRepository.GetAllOrderedByAsync(n => n.Titulo);
                var response = _mapper.Map<List<ArtigoResponseDto>>(artigo);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<ArtigoRequestDto> Alterar(Guid id, ArtigoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Buscar o artigo pelo id (incluindo verificações se quiser incluir relacionamentos)
                var artigo = await _unitOfWork.ArtigoRepository.GetById(id);
                if (artigo == null)
                    throw new ApplicationException("artigo não encontrado para edição. Verifique o ID informado");
                #endregion
                #region 2  Mapear as alterações do request para o objeto existente
                _mapper.Map(request, artigo);
                #endregion
                #region 3 Validar (se desejar) e persistir
                await _unitOfWork.ArtigoRepository.UpdateAsync(artigo);
                #endregion
                #region Commitar a transação
                await _unitOfWork.CommitAsync();
                #endregion
                #region 4 Mapear para o DTO de resposta (poderia ser um ResponseDto específico)
                var response = _mapper.Map<ArtigoRequestDto>(artigo);
                return response;
                #endregion
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao alterar o artigo.", ex);
            }
        }

        public async Task<List<ArtigoResponseDto>> ConsultarArtigo()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var artigo = await _unitOfWork.ArtigoRepository.GetAllOrderedByAsync(n => n.Titulo);
                var response = _mapper.Map<List<ArtigoResponseDto>>(artigo);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<ArtigoResponseDto> ConsultarArtigoPorId(Guid id)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var artigo = await _unitOfWork.ArtigoRepository.GetByIdAsync(id);
                var response = _mapper.Map<ArtigoResponseDto>(artigo);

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
