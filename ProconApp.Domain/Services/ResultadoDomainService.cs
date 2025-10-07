using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Resultado;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{

    public class ResultadoDomainService : IResultadoDomainService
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
        public ResultadoDomainService
       (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ResultadoResponseDto> Criar(ResultadoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region Verificar se já existe um nome para o nivel
                if ( await _unitOfWork.ResultadoRepository.ResultadoInUse(nameof(request.NomeResultado)) != null)
                {
                    throw new ApplicationException(
                                       "O nível informado já está em uso . Por favor, tente outro");
                }
                #endregion
                #region Preenchendoo id, e o nome
                var resultado = _mapper.Map<Resultado>(request);
                //nivel.Status = Status.Ativo;
                resultado.IdResultado = Guid.NewGuid();
                #endregion
                #region Cadastrar o nível
                await _unitOfWork.ResultadoRepository.AddAsync(resultado);
                await _unitOfWork.CommitAsync();
                var response = _mapper.Map<ResultadoResponseDto>(resultado);
                return response;
                #endregion

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<ResultadoRequestDto> ObterPorId(Guid idResultado)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var resultado = _unitOfWork.ResultadoRepository.GetById(idResultado);
                if (resultado == null)
                    throw new ApplicationException("resultado não encontrado. Verifique o ID informado.");
                var response = _mapper.Map<ResultadoRequestDto>(resultado);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<List<ResultadoResponseDto>> ConsultarResultado()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var resultado = await _unitOfWork.ResultadoRepository.GetAllAsync();
                var response = _mapper.Map<List<ResultadoResponseDto>>(resultado);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<ResultadoResponseDto>> ConsultarResultadoOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var resultado = await _unitOfWork.ResultadoRepository.GetAllOrderedByAsync(n => n.NomeResultado);
                var response = _mapper.Map<List<ResultadoResponseDto>>(resultado);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        //public async Task<ResultadoRequestDto> Alterar(Guid id, ResultadoRequestDto request)
        //{
        //    await _unitOfWork.BeginTransactionAsync();
        //    try
        //    {
        //        var resultado = _unitOfWork.ResultadoRepository.GetById(id);
        //        if (resultado == null)
        //            throw new ApplicationException("Resultado não encontrado para edição. Verifique o ID informado");
        //        _mapper.Map(request, resultado);
        //        await _unitOfWork.ResultadoRepository.UpdateAsync(resultado);
        //        await _unitOfWork.CommitAsync();
        //        var response = _mapper.Map<ResultadoRequestDto>(resultado);
        //        return response;
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackAsync();
        //        throw;
        //    }
        //}


    }
}
