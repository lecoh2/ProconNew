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
    public class GrupoReclamantesDenunciaDomainService : IGrupoReclamantesDenunciaDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoReclamantesDenunciaDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<bool> AdicionarGrupoReclamantesDenunciaAsync(Guid idDenuncia, Guid idReclamante)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 buscar atendimento e empresa
                var denuncia = await _unitOfWork.DenunciaRepository.GetByIdAsync(idDenuncia);
                if (denuncia == null)
                    throw new ApplicationException("Denuncia não encontrado");
                var pessoa = await _unitOfWork.PessoaRepository.GetById(idReclamante);
                if (pessoa == null)
                    throw new ApplicationException("Pessoa não encontrada");
                #endregion
                var grupoReclamantesDenuncia = new GrupoReclamantesDenuncia
                {
                    IdDenuncia = idDenuncia,
                    IdReclamante = idReclamante,
                };
                await _unitOfWork.GrupoReclamantesDenunciaRepository.AddAsync(grupoReclamantesDenuncia);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao adicionar reclamante da denuncia.", ex);
            }
        }
        public async Task<bool> RemoverGrupoReclamantesDenunciaAsync(Guid idReclamante, Guid idDenuncia)
        {
            //verificar se os ids ão validos
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var entidade = await _unitOfWork.GrupoReclamantesDenunciaRepository.GetByIdGrupoReclamantesIdDenuncia(idReclamante, idDenuncia);

                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamante e empresa não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoReclamantesDenunciaRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

                await _unitOfWork.CommitAsync();
                return true;
                #endregion
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao remover a reclamada da denúncia.", ex);
            }
        }
    }
}
