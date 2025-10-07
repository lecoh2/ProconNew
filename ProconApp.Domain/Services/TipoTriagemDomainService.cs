using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using TipoTriagem = ProconApp.Domain.Models.Entities.TipoTriagem;

namespace ProconApp.Domain.Services
{
    public class TipoTriagemDomainService : ITipoTriagemDomainService
    {
        //private readonly INivelRepository _nivelRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        //construtor para injeção de dependência
        //(inicializar a interface do repositório)
        //public NivelDomainService
        //(INivelRepository nivelRepository, IMapper mapper)
        //{
        //    _nivelRepository = nivelRepository;
        //    _mapper = mapper;
        //}
        public TipoTriagemDomainService
       (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TipoTriagemResponseDto> Criar(TipoTriagemRequestDto resquest)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region Verificar se já existe um nome para o Tipo Triagem
                if (_unitOfWork.TipoTriagemRepository.TipoTriagemInUse(resquest.NomeTipoTriagem) != null)
                {
                    throw new ApplicationException(
                                       "O Tipo de triagem já está em uso . Por favor, tente outro");
                }
                #endregion
                #region Preenchendoo id, e o nome
                var tipoTriagem = _mapper.Map<TipoTriagem>(resquest);
                //nivel.Status = Status.Ativo;
                tipoTriagem.IdTipoTriagem = Guid.NewGuid();
                tipoTriagem.Status = Status.Ativo;
                #endregion
                #region Cadastrar o tipo de triagem
                await _unitOfWork.TipoTriagemRepository.AddAsync(tipoTriagem);
                await _unitOfWork.CommitAsync();
                var response = _mapper.Map<TipoTriagemResponseDto>(tipoTriagem);
                return response;
                #endregion

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<TipoTriagemResponseDto>> ConsultarTipoTriagem()
        {
            // await _unitOfWork.BeginTransactionAsync();
            //var sexo = _sexoRepository.GetAll();
            //var response = _mapper.Map<List<SexoResponseDto>>(sexo);
            //return response;
            try
            {
                var tipoTriagem = await _unitOfWork.TipoTriagemRepository
             .GetAllAsync(t => t.Status == Status.Ativo); // ✅ filtra apenas os ativos
                var response = _mapper.Map<List<TipoTriagemResponseDto>>(tipoTriagem);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<TipoTriagemRequestDto> Alterar(Guid id, TipoTriagemRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var tipoTriagem = await _unitOfWork.TipoTriagemRepository.GetByIdAsync(id);
                if (tipoTriagem == null)
                    throw new ApplicationException("Tipo de Triagem não encontrada para edição. Verifique o ID informado");
                _mapper.Map(request, tipoTriagem);

                await _unitOfWork.TipoTriagemRepository.UpdateAsync(tipoTriagem);
                await _unitOfWork.CommitAsync(); // ✅ commit da transação

                var response = _mapper.Map<TipoTriagemRequestDto>(tipoTriagem);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<TipoTriagemResponseDto> ConsultarPorId(Guid idTipoTriagem)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var tipoTriagem = await _unitOfWork.TipoTriagemRepository.GetByIdAsync(idTipoTriagem);
                if (tipoTriagem == null)
                    throw new ApplicationException("Tipo Triagem não encontrada. Verifique o ID informado.");
                var response = _mapper.Map<TipoTriagemResponseDto>(tipoTriagem);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<bool> ExcluirTipoTriagemAsync(Guid id)
        {

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Verificar se o vínculo entre a reclamação e a reclamante existe
                var tipoTriagem = await _unitOfWork.TipoTriagemRepository.GetByIdAsync(id);

                if (tipoTriagem == null)
                    throw new ApplicationException("Tipo triagem não encontrado.");

                #endregion
                #region 2 Remover a entidade da tabela 'GrupoReclamadas'
                tipoTriagem.Status = Status.Inativo;
                await _unitOfWork.TipoTriagemRepository.UpdateAsync(tipoTriagem); // Passando a entidade aqui, não um valor booleano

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
