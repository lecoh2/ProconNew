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
    public class GrupoArtigoDenunciaDomainService : IGrupoArtigoDenunciaDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoArtigoDenunciaDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AdicionarArtigoDenunciaAsync(Guid idDenuncia, Guid idArtigo)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 buscar atendimento e empresa
                var denuncia = await _unitOfWork.DenunciaRepository.GetByIdAsync(idDenuncia);
                if (denuncia == null)
                    throw new ApplicationException("Aendimento não encontrado");
                var artigo = await _unitOfWork.ArtigoRepository.GetById(idArtigo);
                if (artigo == null)
                    throw new ApplicationException("Empresa não encontrada");
                #endregion
                var grupoArtigoDenuncia = new GrupoArtigosDenuncia
                {
                    IdDenuncia = idDenuncia,
                    IdArtigo = idArtigo,
                };
                await _unitOfWork.GrupoArtigoDenunciaRepository.AddAsync(grupoArtigoDenuncia);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao adicionar reclamada aoao atendimento.", ex);
            }
        }


        public async Task<bool> RemoverArtigoDenunciaAsync(Guid idArtigo, Guid idDenuncia)
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var entidade = await _unitOfWork.GrupoArtigoDenunciaRepository.GetByIdArtigoDenuncia(idArtigo, idDenuncia);

                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamada e empresa não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoArtigoDenunciaRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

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