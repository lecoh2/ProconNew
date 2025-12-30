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
    public class GrupoReclamantesAtendimentoPJDomainService : IGrupoReclamantesAtendimentoPJDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoReclamantesAtendimentoPJDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<bool> AdicionarGrupoReclamantesAtendimentoPJAsync(Guid idAtendimento, Guid idReclamante)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 buscar atendimento e empresa
                var atendimento = await _unitOfWork.AtendimentoRepository.GetById(idAtendimento);
                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrado");
                var pessoa = await _unitOfWork.PessoaRepository.GetById(idReclamante);
                if (pessoa == null)
                    throw new ApplicationException("Pessoa não encontrada");
                #endregion
                var grupoReclamantesAtendimentoPj = new GrupoReclamantesAtendimentoPJ
                {
                    IdAtendimento = idAtendimento,
                    IdReclamante = idReclamante,
                };
                await _unitOfWork.GrupoReclamantesAtendimentoPJRepository.AddAsync(grupoReclamantesAtendimentoPj);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao adicionar reclamante ao atendimento.", ex);
            }
        }
        public async Task<bool> RemoverGrupoReclamantesAtendimentoPJAsync(Guid idReclamante, Guid idAtendimento)
        {
            //verificar se os ids ão validos
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var entidade = await _unitOfWork.GrupoReclamantesAtendimentoPJRepository.GetByIdGrupoReclamantesIAtendimentoPJ(idReclamante, idAtendimento);

                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamante e empresa não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoReclamantesAtendimentoPJRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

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
