using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Locais;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class LocaisDomainService : ILocaisDomainService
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
        public LocaisDomainService
       (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LocaisRequestDto> Alterar(Guid id, LocaisRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var locais = await _unitOfWork.LocaisRepository.GetById(id);
                if (locais == null)
                    throw new ApplicationException("Local não encontrado para edição. Verifique o ID informado");

                _mapper.Map(request, locais);

                await _unitOfWork.LocaisRepository.UpdateAsync(locais);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<LocaisRequestDto>(locais);
                return response;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao alterar o acordo.", ex);
            }
        }

       

        public async Task<List<LocaisResponseDto>> ConsultarLocaisOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var locais = await _unitOfWork.LocaisRepository.GetAllOrderedByAsync(n => n.NomeLocalizacao);
                var response = _mapper.Map<List<LocaisResponseDto>>(locais);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<LocaisResponseDto> Criar(LocaisRequestDto resquest)
        {
            // Inicia transação
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Verifica se já existe acordo com o mesmo nome
                var locaisExistente = await _unitOfWork.LocaisRepository.LocaisInUse(resquest.NomeLocalizacao);
                if (locaisExistente != null)
                {
                    throw new ApplicationException("O local já está em uso. Por favor, tente outro.");
                }

                // Mapeia o DTO para entidade
                var locais = _mapper.Map<Locais>(resquest);
                locais.IdLocais = Guid.NewGuid();

                // Adiciona e confirma
                await _unitOfWork.LocaisRepository.AddAsync(locais);
                await _unitOfWork.CommitAsync();

                // Mapeia para DTO de resposta
                var response = _mapper.Map<LocaisResponseDto>(locais);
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
