using AutoMapper;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Sexo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Contracts.Repositories;

namespace ProconApp.Domain.Services
{
    public class SexoDomainService : ISexoDomainService
    {
        //atributo
        // private readonly ISexoRepository _sexoRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        //construtor para injeção de dependência
        //(inicializar a interface do repositório)
        //public SexoDomainService
        //(ISexoRepository sexoRepository, IMapper mapper)
        //{
        //    _sexoRepository = sexoRepository;
        //    _mapper = mapper;
        //}
        public SexoDomainService
      (IUnitOfWork unitOfWork,  IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
      
        public async Task<SexoResponseDto> Criar(SexoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region Verificar se já existe um nome para o sexo
                if (_unitOfWork.SexoRepository.SexInUse(nameof(request.NomeSexo)) != null)
                {
                    throw new ApplicationException(
                     "O Sexo informado já está em uso. Por favor, tente outro");
                }
                #endregion
                #region Preenchendoo id, e o nome
                var sexo = _mapper.Map<Sexo>(request);
                sexo.IdSexo = Guid.NewGuid();
                #endregion
                #region Cadastrar o sexo
                await _unitOfWork.SexoRepository.AddAsync(sexo);
                await _unitOfWork.CommitAsync(); // ✅ commit da transação
                var response = _mapper.Map<SexoResponseDto>(sexo);
                return response;
                #endregion
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<SexoRequestDto> ObterPorId(Guid idSexo)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var sexo = await _unitOfWork.SexoRepository.GetByIdAsync(idSexo);
                if (sexo == null)
                    throw new ApplicationException("Sexo não encontrada. Verifique o ID informado.");

                var response = _mapper.Map<SexoRequestDto>(sexo);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

       
        public async Task<List<SexoResponseDto>> ConsultarSexo()
        {
           // await _unitOfWork.BeginTransactionAsync();
            //var sexo = _sexoRepository.GetAll();
            //var response = _mapper.Map<List<SexoResponseDto>>(sexo);
            //return response;
            try
            {
                var sexo = await _unitOfWork.SexoRepository.GetAllAsync(); // usa o novo método
                var response = _mapper.Map<List<SexoResponseDto>>(sexo);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<SexoRequestDto> Alterar(Guid id, SexoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var sexo = await _unitOfWork.SexoRepository.GetByIdAsync(id);
                if (sexo == null)
                    throw new ApplicationException("Sexo não encontrado para edição. Verifique o ID informado");
                _mapper.Map(request, sexo);

                await _unitOfWork.SexoRepository.UpdateAsync(sexo);
                await _unitOfWork.CommitAsync(); // ✅ commit da transação

                var response = _mapper.Map<SexoRequestDto>(sexo);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


    }
}
