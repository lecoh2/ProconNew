using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Services
{
    public class AcordosDomainService : IAcordoDomainService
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
        public AcordosDomainService
       (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AcordosResponseDto> Criar(AcordosRequestDto resquest)
        {
            // Inicia transação
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Verifica se já existe acordo com o mesmo nome
                var acordoExistente = await _unitOfWork.AcordosRepository.AcordoInUse(resquest.NomeAcordo);
                if (acordoExistente != null)
                {
                    throw new ApplicationException("O acordo já está em uso. Por favor, tente outro.");
                }

                // Mapeia o DTO para entidade
                var acordo = _mapper.Map<Acordos>(resquest);
                acordo.IdAcordo = Guid.NewGuid();

                // Adiciona e confirma
                await _unitOfWork.AcordosRepository.AddAsync(acordo);
                await _unitOfWork.CommitAsync();

                // Mapeia para DTO de resposta
                var response = _mapper.Map<AcordosResponseDto>(acordo);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<List<AcordosResponseDto>> ConsultarAcordoOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var acordos = await _unitOfWork.AcordosRepository.GetAllOrderedByAsync(n => n.NomeAcordo);
                var response = _mapper.Map<List<AcordosResponseDto>>(acordos);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<AcordosRequestDto> Alterar(Guid id, AcordosRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var acordo = await _unitOfWork.AcordosRepository.GetById(id);
                if (acordo == null)
                    throw new ApplicationException("Acordo não encontrado para edição. Verifique o ID informado");

                _mapper.Map(request, acordo);

                await _unitOfWork.AcordosRepository.UpdateAsync(acordo);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<AcordosRequestDto>(acordo);
                return response;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao alterar o acordo.", ex);
            }
        }



    }
}
