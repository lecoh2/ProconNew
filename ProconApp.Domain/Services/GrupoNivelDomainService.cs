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
    public class GrupoNivelDomainService : IGrupoNiveisDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoNivelDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AdicionarNivelAsync(Guid idUsuario, Guid idNivel)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var usuario = await _unitOfWork.UsuarioRepository.GetById(idUsuario);
                if (usuario == null)
                    throw new ApplicationException("Usuário não encontrada.");

                var nivel = await _unitOfWork.NivelRepository.GetByIdSetor(idNivel);
                if (nivel == null)
                    throw new ApplicationException("Nivel não encontrado.");


                // Verifica se já existe o vínculo
                var existente = await _unitOfWork.GrupoNiveisRepository.ExistUsuarioNivelAsync
       (idUsuario, idNivel);
                if (existente != null)
                    throw new ApplicationException("Esse USuario já está vinculado a esse Setor.");

                var grupoNivel = new GrupoNiveis
                {
                    IdUsuario = idUsuario,
                    IdNivel = idNivel,

                };

                await _unitOfWork.GrupoNiveisRepository.AddAsync(grupoNivel);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> RemoverNivelAsync(Guid idUsuario, Guid idNivel)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre o usuario e a setor existe
                var entidade = await _unitOfWork.GrupoNiveisRepository.GetByIdUsuarioIdNivel(idUsuario, idNivel);
                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamante e empresa não encontrado.");
                #endregion
                #region 2 Remover a entidade da tabela 'GrupoSetores'
                await _unitOfWork.GrupoNiveisRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

                await _unitOfWork.CommitAsync();
                return true;
                #endregion
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao remover a o setor do usuario.", ex);
            }
        }


    }

}
