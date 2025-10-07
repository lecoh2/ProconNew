using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class GrupoReclamadaAtendimentoDomainService : IGrupoReclamandasAtendimentoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoReclamadaAtendimentoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<bool> AdicionarReclamadaAtendimentoAsync(Guid idAtendimento, Guid idReclamada)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 buscar atendimento e empresa
                var atendimento = await _unitOfWork.AtendimentoRepository.GetById(idAtendimento);
                if (atendimento == null)
                    throw new ApplicationException("Aendimento não encontrado");
                var empresa = await _unitOfWork.PessoaRepository.GetById(idReclamada);
                if (empresa == null)
                    throw new ApplicationException("Empresa não encontrada");
                #endregion
                var grupoReclamadasAtendimento = new GrupoReclamadasAtendimento
                {
                    IdAtendimento = idAtendimento,
                    IdReclamada = idReclamada,
                };
                await _unitOfWork.GrupoReclamadasAtendimentoRepository.AddAsync(grupoReclamadasAtendimento);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch(Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao adicionar reclamada ao atendimento.", ex);
            }
        }

        public async Task<bool> RemoverReclamadaAtendimentoAsync(Guid idReclamada, Guid idAtendimento)
        {
            //verificar se os ids ão validos
            if (idAtendimento == Guid.Empty)
                throw new ArgumentException("IdAtendimento inválido.");
          

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1 Verificar se o vínculo entre a atendimento e a reclamada existe
                var entidade = await _unitOfWork.GrupoReclamadasAtendimentoRepository.GetByIdReclamadasIAtendimento(idReclamada, idAtendimento);

                if (entidade == null)
                    throw new ApplicationException("Vinculo entre atendimento e empresa não encontrado");
                #endregion
                #region 2 Remover a entidade da tabela GrupoReclamadasAtendimento
                await _unitOfWork.GrupoReclamadasAtendimentoRepository.RemoveAsync(entidade);

                #endregion

                #region 3 comitando e salvando 
                await _unitOfWork.CommitAsync();
                return true;
                #endregion
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao remover a reclamada do atendimento.", ex);
            }
        }
    }
}
