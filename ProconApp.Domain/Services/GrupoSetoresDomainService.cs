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
    public class GrupoSetoresDomainService : IGrupoSetoresDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GrupoSetoresDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> AdicionarSetorAsync(Guid idUsuario, Guid idSetor)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var usuario = await _unitOfWork.UsuarioRepository.GetById(idUsuario);
                if (usuario == null)
                    throw new ApplicationException("Usuário não encontrada.");

                var setor = await _unitOfWork.SetoresRepository.GetByIdAsync(idSetor);
                if (setor == null)
                    throw new ApplicationException("Empresa não encontrada.");


                // Verifica se já existe o vínculo
                var existente = await _unitOfWork.GrupoSetoresRepository.ExistUsuarioSetorAsync
       (idUsuario, idSetor);
                if (existente != null)
                    throw new ApplicationException("Esse USuario já está vinculado a esse Setor.");

                var grupoSetor = new GrupoSetores
                {
                    IdUsuario = idUsuario,
                    IdSetor = idSetor,

                };

                await _unitOfWork.GrupoSetoresRepository.AddAsync(grupoSetor);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }  

        public async Task<bool> RemoverSetorAsync(Guid idUsuario, Guid idSetor)
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre o usuario e a setor existe
                var entidade = await _unitOfWork.GrupoSetoresRepository.GetByIdUSuarioIdSetor(idUsuario, idSetor);
                if (entidade == null)
                    throw new ApplicationException($"Vínculo entre reclamante e empresa não encontrado.");
                #endregion
                #region 2 Remover a entidade da tabela 'GrupoSetores'
                await _unitOfWork.GrupoSetoresRepository.RemoveAsync(entidade); // Passando a entidade aqui, não um valor booleano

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
