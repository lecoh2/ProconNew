using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.AtendimentoStatus;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class AtendimentoStatusDomainService : IAtendimentoStatusDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AtendimentoStatusDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AtendimentoStatusRequestDto> Alterar(Guid id, AtendimentoStatusRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var atendimentoStatus = await _unitOfWork.AtendimentoStatusRepository.GetById(id);
                if (atendimentoStatus == null)
                    throw new ApplicationException("Atendiemento Status não encontrado para edição. Verifique o ID informado");

                _mapper.Map(request, atendimentoStatus);

                await _unitOfWork.AtendimentoStatusRepository.UpdateAsync(atendimentoStatus);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<AtendimentoStatusRequestDto>(atendimentoStatus);
                return response;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao alterar o Atendimento Status.", ex);
            }
        }
    

        public async Task<List<AtendimentoStatusResponseDto>> ConsultarAcordoOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var atendimentoStatus = await _unitOfWork.AtendimentoStatusRepository.GetAllOrderedByAsync(n => n.NomeStatus);
                var response = _mapper.Map<List<AtendimentoStatusResponseDto>>(atendimentoStatus);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<AtendimentoStatusResponseDto> Criar(AtendimentoStatusRequestDto resquest)
        {
            // Inicia transação
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Verifica se já existe acordo com o mesmo nome
                var atendimentoStatusExistente = await _unitOfWork.AtendimentoStatusRepository.AtendimentoStatusInUse(resquest.NomeStatus);
                if (atendimentoStatusExistente != null)
                {
                    throw new ApplicationException("O atendimento já está em uso. Por favor, tente outro.");
                }

                // Mapeia o DTO para entidade
                var atenndimentoStatus = _mapper.Map<AtendimentoStatus>(resquest);
                atenndimentoStatus.IdAtendimentoStatus = Guid.NewGuid();

                // Adiciona e confirma
                await _unitOfWork.AtendimentoStatusRepository.AddAsync(atenndimentoStatus);
                await _unitOfWork.CommitAsync();

                // Mapeia para DTO de resposta
                var response = _mapper.Map<AtendimentoStatusResponseDto>(atenndimentoStatus);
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
