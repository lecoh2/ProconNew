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
    public class GrupoRepresentanteAtendimentoJuridicoDomainService : IGrupoRepresentanteAtendimentoJuridicoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoRepresentanteAtendimentoJuridicoDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<bool> AdicionarGrupoRepresentanteAtendimentoJuridicoAsync(Guid idAtendimento, Guid idReclamada)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var atendimento = await _unitOfWork.AtendimentoRepository.GetById(idAtendimento);
                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrada.");

                var reclamante = await _unitOfWork.PessoaRepository.GetById(idReclamada);
                if (reclamante == null)
                    throw new ApplicationException("Reclamante não encontrado.");

                // Verifica se já existe o vínculo
                var existente = await _unitOfWork.GrupoRepresentanteAtendimentoJuridicoRepository
                    .ExistRepresentanteJuridicoAtendimentosAsync(idAtendimento, idReclamada);

                if (existente != null)
                    throw new ApplicationException("Esse reclamante já está vinculado a essa reclamação.");

                var grupoRepresentanteJuridico = new GrupoRepresentanteAtendimentoJuridico
                {
                    IdAtendimento = idAtendimento,
                    IdReclamada = idReclamada
                };

                await _unitOfWork.GrupoRepresentanteAtendimentoJuridicoRepository.AddAsync(grupoRepresentanteJuridico);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

    

        public async Task<bool> RemoverGrupoRepresentanteReclamantesJuridicoAsync(Guid idReclamada, Guid idAtendimento)
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var entidade = await _unitOfWork.GrupoRepresentanteAtendimentoJuridicoRepository.GetByIdRepresentanteIAtendimentoJuridico(idReclamada, idAtendimento);

                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamada e empresa não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoRepresentanteAtendimentoJuridicoRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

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