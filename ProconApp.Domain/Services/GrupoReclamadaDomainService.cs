using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Services
{
    public class GrupoReclamadaDomainService : IGrupoReclamandasDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoReclamadaDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AdicionarReclamadaAsync(Guid idReclamacao, Guid idReclamada)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetById(idReclamacao);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamação não encontrada.");

                var empresa = await _unitOfWork.PessoaRepository.GetById(idReclamada);
                if (empresa == null)
                    throw new ApplicationException("Empresa não encontrada.");


                // Verifica se já existe o vínculo
                var existente = await _unitOfWork.GrupoReclamadasRepository
                    .ExistReclamadaReclamacaosAsync(idReclamacao, idReclamada);
                if (existente != null)
                    throw new ApplicationException("Esse empresa já está vinculada a essa reclamação.");

                var grupoReclamadas = new GrupoReclamadas
                {
                    IdReclamacao = idReclamacao,
                    IdReclamada = idReclamada,

                };

                await _unitOfWork.GrupoReclamadasRepository.AddAsync(grupoReclamadas);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<bool> RemoverReclamadaAsync(Guid idReclamada,Guid idReclamacao )
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamada existe
                var entidade = await _unitOfWork.GrupoReclamadasRepository.GetByIdReclamadaIdReclamacao(idReclamada, idReclamacao);
                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamante e empresa não encontrado.");
                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoReclamadasRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

                await _unitOfWork.CommitAsync();
                return true;
                #endregion
            }
            catch(Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao remover a reclamada do atendimento.", ex);
            }
        }

    }
}
