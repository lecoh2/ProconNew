using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class NivelDomainService : INivelDomainService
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
        public NivelDomainService
       (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<NivelResponseDto> Criar(NivelRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region Verificar se já existe um nome para o nivel
                if (_unitOfWork.NivelRepository.NivelInUse(nameof(request.NomeNivel)) != null)
                {
                    throw new ApplicationException(
                                       "O nível informado já está em uso . Por favor, tente outro");
                }
                #endregion
                #region Preenchendoo id, e o nome
                var nivel = _mapper.Map<Niveis>(request);
                //nivel.Status = Status.Ativo;
                nivel.IdNivel = Guid.NewGuid();
                #endregion
                #region Cadastrar o nível
                await _unitOfWork.NivelRepository.AddAsync(nivel);
                await _unitOfWork.CommitAsync();
                var response = _mapper.Map<NivelResponseDto>(nivel);
                return response;
                #endregion

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<NivelRequestDto> ObterPorId(Guid idNivel)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var nivel = _unitOfWork.NivelRepository.GetById(idNivel);
                if (nivel == null)
                    throw new ApplicationException("Nível não encontrada. Verifique o ID informado.");
                var response = _mapper.Map<NivelRequestDto>(nivel);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<NivelResponseDto>> ConsultarNivel()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var nivel = await _unitOfWork.NivelRepository.GetAllAsync();
                var response = _mapper.Map<List<NivelResponseDto>>(nivel);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<NivelResponseDto>> ConsultarNivelOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
               // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var niveis = await _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var response = _mapper.Map<List<NivelResponseDto>>(niveis);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<NivelRequestDto> Alterar(Guid id, NivelRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var nivel = _unitOfWork.NivelRepository.GetById(id);
                if (nivel == null)
                    throw new ApplicationException("Nivel não encontrado para edição. Verifique o ID informado");
                _mapper.Map(request, nivel);
                await _unitOfWork.NivelRepository.UpdateAsync(nivel);
                await _unitOfWork.CommitAsync();
                var response = _mapper.Map<NivelRequestDto>(nivel);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<NivelResponseDto>> ConsultarNivelPorNome(string? nome)
        {
            try
            {
                var nivel = await _unitOfWork.NivelRepository.GetNivelPorNomeAsync(nome);
                var response = _mapper.Map<List<NivelResponseDto>>(nivel);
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

