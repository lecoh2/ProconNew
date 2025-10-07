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
    public class GrupoArtigoAtendimentoDomainService : IGrupoArtigoAtendimentoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoArtigoAtendimentoDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AdicionarArtigoAtendimentoAsync(Guid idAtendimento, Guid idArtigo)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 buscar atendimento e empresa
                var atendimento = await _unitOfWork.AtendimentoRepository.GetById(idAtendimento);
                if (atendimento == null)
                    throw new ApplicationException("Aendimento não encontrado");
                var artigo = await _unitOfWork.ArtigoRepository.GetById(idArtigo);
                if (artigo == null)
                    throw new ApplicationException("Empresa não encontrada");
                #endregion
                var grupoArigoAtendimento = new GrupoArtigosAtendimento
                {
                    IdAtendimento = idAtendimento,
                    IdArtigo = idArtigo,
                };
                await _unitOfWork.GrupoArtigoAtendimentoRepository.AddAsync(grupoArigoAtendimento);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao adicionar reclamada aoao atendimento.", ex);
            }
        }


        public async Task<bool> RemoverArtigoAtendiemntoAsync(Guid idArtigo, Guid idAtendimento)
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var entidade = await _unitOfWork.GrupoArtigoAtendimentoRepository.GetByIdArtigoAtendimento(idArtigo, idAtendimento);

                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamada e empresa não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                await _unitOfWork.GrupoArtigoAtendimentoRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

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

