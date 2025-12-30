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
    public class GrupoReclamadasDenunciaDomainService : IGrupoReclamadasDenunciaDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoReclamadasDenunciaDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<bool> AdicionarReclamadaDenunciaAsync(Guid idDenuncia, Guid idReclamada)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 buscar atendimento e empresa
                var denuncia = await _unitOfWork.DenunciaRepository.GetByIdAsync(idDenuncia);
                if (denuncia == null)
                    throw new ApplicationException("Denuncia não encontrada");
                var empresa = await _unitOfWork.PessoaRepository.GetById(idReclamada);
                if (empresa == null)
                    throw new ApplicationException("Empresa não encontrada");
                #endregion
                var grupoReclamadasDenuncia = new GrupoReclamadasDenuncia
                {
                    IdDenuncia = idDenuncia,
                    IdReclamada = idReclamada,
                };
                await _unitOfWork.GrupoReclamadasDenunciaRepository.AddAsync(grupoReclamadasDenuncia);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao adicionar reclamada a denúncia.", ex);
            }
        }

        public async Task<bool> RemoverReclamadaDenunciaAsync(Guid idReclamada, Guid idDenuncia)
        {
            //verificar se os ids ão validos
            if (idDenuncia == Guid.Empty)
                throw new ArgumentException("IdDenucia inválida.");


            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1 Verificar se o vínculo entre a denucia e a reclamada existe
                var entidade = await _unitOfWork.GrupoReclamadasDenunciaRepository.GetByIdReclamadasIdDenuncia(idReclamada, idDenuncia);

                if (entidade == null)
                    throw new ApplicationException("Vinculo entre denúncia e empresa não encontrado");
                #endregion
                #region 2 Remover a entidade da tabela GrupoReclamadasDenuncia
                await _unitOfWork.GrupoReclamadasDenunciaRepository.RemoveAsync(entidade);

                #endregion

                #region 3 comitando e salvando 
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
