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
    public class GrupoReclamantesDomainService : IGrupoReclamantesDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoReclamantesDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AdicionarReclamanteAsync(Guid idReclamacao, Guid idReclamante)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetById(idReclamacao);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamação não encontrada.");

                var reclamante = await _unitOfWork.PessoaRepository.GetById(idReclamante);
                if (reclamante == null)
                    throw new ApplicationException("Reclamante não encontrado.");

                // Verifica se já existe o vínculo
                var existente = await _unitOfWork.GrupoReclamantesRepository
                    .ExistReclamanteReclamacaosAsync(idReclamacao, idReclamante);

                if (existente != null)
                    throw new ApplicationException("Esse reclamante já está vinculado a essa reclamação.");

                var grupoReclamantes = new GrupoReclamantes
                {
                    IdReclamacao = idReclamacao,
                    IdReclamante = idReclamante
                };

                await _unitOfWork.GrupoReclamantesRepository.AddAsync(grupoReclamantes);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        public async Task<bool> RemoverReclamantesAsync(Guid idReclamante, Guid  idReclamacao)
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var entidade = await _unitOfWork.GrupoReclamantesRepository.GetByIdReclamantesIdReclamacao(idReclamante, idReclamacao);

                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamante e empresa não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoReclamantesRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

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