using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class SetoresDomainService : ISetoresDomainService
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
        public SetoresDomainService
      (IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SetoresResponseDto> Criar(SetoresRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region Verificar se já existe um nome para o sexo
                if (_unitOfWork.SetoresRepository.SetoresInUse(nameof(request.NomeSetor)) != null)
                {
                    throw new ApplicationException(
                     "O Setor informado já está em uso. Por favor, tente outro");
                }
                #endregion
                #region Preenchendoo id, e o nome
                var setor = _mapper.Map<Setor>(request);
                setor.IdSetor = Guid.NewGuid();
                #endregion
                #region Cadastrar o setor
                await _unitOfWork.SetoresRepository.AddAsync(setor);
                await _unitOfWork.CommitAsync(); // ✅ commit da transação
                var response = _mapper.Map<SetoresResponseDto>(setor);
                return response;
                #endregion
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<SetoresRequestDto> ObterPorId(Guid idSetor)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var setor = await _unitOfWork.SetoresRepository.GetByIdAsync(idSetor);
                if (setor == null)
                    throw new ApplicationException("Setor não encontrada. Verifique o ID informado.");

                var response = _mapper.Map<SetoresRequestDto>(setor);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        public async Task<List<SetoresResponseDto>> ConsultarSetores()
        {
            // await _unitOfWork.BeginTransactionAsync();
            //var sexo = _sexoRepository.GetAll();
            //var response = _mapper.Map<List<SexoResponseDto>>(sexo);
            //return response;
            try
            {
                var setor = await _unitOfWork.SetoresRepository.GetAllAsync(); // usa o novo método
                var response = _mapper.Map<List<SetoresResponseDto>>(setor);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<SetoresRequestDto> Alterar(Guid id, SetoresRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var setor = await _unitOfWork.SetoresRepository.GetByIdAsync(id);
                if (setor == null)
                    throw new ApplicationException("Setor não encontrado para edição. Verifique o ID informado");
                _mapper.Map(request, setor);

                await _unitOfWork.SetoresRepository.UpdateAsync(setor);
                await _unitOfWork.CommitAsync(); // ✅ commit da transação

                var response = _mapper.Map<SetoresRequestDto>(setor);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<List<SetoresResponseDto>> ConsultarSetoresOrdem()
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // var nivel = _unitOfWork.NivelRepository.GetAllOrderedByAsync(n => n.NomeNivel);
                var setores = await _unitOfWork.SetoresRepository.GetAllOrderedByAsync(n => n.NomeSetor);
                var response = _mapper.Map<List<SetoresResponseDto>>(setores);

                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<SetoresResponseDto>> ConsultarSetoresPorNome(string? nome)
        {
            try
            {
                var setores = await _unitOfWork.SetoresRepository.GetSetoresPorNomeAsync(nome);
                var response = _mapper.Map<List<SetoresResponseDto>>(setores);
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

