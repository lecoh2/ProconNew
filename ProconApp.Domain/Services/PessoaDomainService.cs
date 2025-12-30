using AutoMapper;
using Newtonsoft.Json;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;

namespace ProconApp.Domain.Services
{
    public class PessoaDomainService : IPessoaDomainService
    {
        //private readonly IPessoaRepository _pessoaRepository;
        //private readonly IEnderecoRepository _enderecoRepository;
        //private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        //public PessoaDomainService(IPessoaRepository pessoaRepository, IMapper mapper, IEnderecoRepository enderecoRepository)
        //{
        //    _pessoaRepository = pessoaRepository;
        //    _mapper = mapper;
        //    _enderecoRepository = enderecoRepository;
        //}
        public PessoaDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<PessoaFisicaResponseDto> Criar(PessoaFisicaRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            if (await _unitOfWork.PessoaRepository.CpfInUseAsync(request.Cpf))
                throw new ApplicationException("O CPF informado já está em uso.");
            //if (await _unitOfWork.PessoaRepository.RgInUseAsync(request.Rg))
            //    throw new ApplicationException("O RG informado já está em uso.");
            //if (await _unitOfWork.PessoaRepository.EmailInUseAsync(request.Email))
            //    throw new ApplicationException("O Email informado já está em uso.");

            try
            {
                // Mapeia e cria a PessoaFisica
                var pessoa = _mapper.Map<PessoaFisica>(request);
                if (FunctionsHelper.ValidadorCPF(pessoa.Cpf) != false)
                {
                    pessoa.IdPessoa = Guid.NewGuid();
                    pessoa.DTCadastro = DateTime.Now;
                    pessoa.Status = Status.Ativo;
                    pessoa.Cpf = FunctionsHelper.RemovePontosTracos(pessoa.Cpf);
                    pessoa.Rg = FunctionsHelper.RemovePontosTracos(pessoa.Rg);
                    pessoa.Telefone = FunctionsHelper.RemovePontosTracosTelefone(pessoa.Telefone);
                    //  pessoa.Email = string.IsNullOrWhiteSpace(pessoa.Email) ? "" : pessoa.Email;
                    pessoa.Email = string.IsNullOrWhiteSpace(pessoa.Email)
                 ? $"nadaconsta_{pessoa.Cpf}@email.com"
                 : pessoa.Email;

                    // Adiciona a pessoa ao repositório e persiste no banco
                    await _unitOfWork.PessoaRepository.AddAsync(pessoa);


                    // Agora que a PessoaFisica foi persistida, mapeia e cria o endereço
                    var endereco = _mapper.Map<Endereco>(request);
                    endereco.IdPessoa = pessoa.IdPessoa; // Atribui o IdPessoa gerado no banco
                    endereco.Cep = FunctionsHelper.RemovePontosTracos(endereco.Cep);
                    endereco.Complemento = "";
                    // Adiciona o endereço ao repositório e persiste
                    await _unitOfWork.EnderecoRepository.AddAsync(endereco);
                    await _unitOfWork.CommitAsync(); // Salva o endereço no banco

                    // Retorna a resposta mapeada
                    var response = _mapper.Map<PessoaFisicaResponseDto>(pessoa);
                    return response;
                }
                else
                {
                    throw new ApplicationException(
                           "Cpf Invalido. Verifique o CPF informado e tente outra vez.");
                }
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar a pessoa física.", ex);
            }
        }
        public async Task<PessoaJuridicaResponseDto> CriarPessoaJuridica(PessoaJuridicaRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();


            if (await _unitOfWork.PessoaRepository.CnpjInUseAsync(request.Cnpj))
                throw new ApplicationException("O CNPJ informado já está em uso.");
            if (await _unitOfWork.PessoaRepository.EmailInUseAsync(request.Email))
                throw new ApplicationException("O Email informado já está em uso.");
            try
            {
                var pessoa = _mapper.Map<PessoaJuridica>(request);
                pessoa.IdPessoa = Guid.NewGuid();
                pessoa.DTCadastro = DateTime.Now;
                pessoa.Status = Status.Ativo;
                pessoa.Telefone = FunctionsHelper.RemovePontosTracosTelefone(pessoa.Telefone);

                await _unitOfWork.PessoaRepository.AddAsync(pessoa);


                var endereco = _mapper.Map<Endereco>(request);
                endereco.IdPessoa = pessoa.IdPessoa; // Atribui o IdPessoa gerado no banco
                endereco.Cep = FunctionsHelper.RemovePontosTracos(endereco.Cep);
                endereco.Complemento = "";
                // Adiciona o endereço ao repositório e persiste
                await _unitOfWork.EnderecoRepository.AddAsync(endereco);
                await _unitOfWork.CommitAsync(); // Salva o endereço no banco


                var response = _mapper.Map<PessoaJuridicaResponseDto>(pessoa);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<PessoaFisicaResponseDto>> ConsultarPessoaFisica(string? nome)
        {
            try
            {
                var pessoasFisicas = await _unitOfWork.PessoaRepository.GetPessoasFisicasComRelacionamentosAsync(nome);
                var response = _mapper.Map<List<PessoaFisicaResponseDto>>(pessoasFisicas);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<PessoaFisicaResponseDto> ConsultarPessoaFisicaPorId(Guid? idPessoa)
        {
            if (idPessoa is null || idPessoa == Guid.Empty)
                throw new ApplicationException("O Id esta vazio ou em branco, por favor verifique novamente.");

            try
            {
                var pessoasFisicas = await _unitOfWork.PessoaRepository.GetPessoasFisicasComIdRelacionamentosAsync(idPessoa.Value);
                var response = _mapper.Map<PessoaFisicaResponseDto>(pessoasFisicas);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<PessoaFisicaResponseDto>> ConsultarPessoaTodasFisica()
        {
            try
            {
                var pessoasFisicas = await _unitOfWork.PessoaRepository.GetPessoasFisicasTodasComRelacionamentosAsync();
                var response = _mapper.Map<List<PessoaFisicaResponseDto>>(pessoasFisicas);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        //public async Task<PagedResult<PessoaFisicaResponseDto>> ConsultarPessoaFisicaCompletaComPaginacaoAsync(
        //      int pageNumber,
        //      int pageSize,
        //      string? searchValue = null,
        //      string? sortColumn = null,
        //      string? sortDir = null)
        //{
        //    var paged = await _unitOfWork.PessoaRepository.GetPessoaFisicaCompletaComPaginacaoAsync(
        //        pageNumber, pageSize, searchValue, sortColumn, sortDir);

        //    return paged ?? new PagedResult<PessoaFisicaResponseDto>
        //    {
        //        Items = new List<PessoaFisicaResponseDto>(),
        //        TotalCount = 0,
        //        PageNumber = pageNumber,
        //        PageSize = pageSize
        //    };
        //}
        public async Task<PagedResult<PessoaFisicaResponseDto>> ConsultarPessoaFisicaCompletaComPaginacaoAsync(
int pageNumber,
int pageSize,
string? searchTerm = null)  // adiciona searchTerm
        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.PessoaRepository
                    .GetPessoaFisicaCompletaComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<PessoaFisicaResponseDto>
                    {
                        Items = new List<PessoaFisicaResponseDto>(),
                        TotalCount = 0,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }

                return paged;
            }
            catch (InvalidOperationException)
            {
                // propaga exceção específica
                throw;
            }
            catch (Exception ex)
            {
                // mantém log/throw
                throw new ApplicationException("Erro ao consultar o Atendimento.", ex);
            }
        }


        public async Task<PessoaFisicaResponseDto> ConsultarPessoaFisicaCpfEmailNome(string? cpf, string? email, string? nome)
        {
            try
            {
                var pessoa = await _unitOfWork.PessoaRepository.ConsultarPorCpfEmailNome(cpf, email, nome);

                if (pessoa == null)
                    throw new ApplicationException("Pessoa não encontrada.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                return _mapper.Map<PessoaFisicaResponseDto>(pessoa);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<PessoaJuridicaResponseDto> ConsultarPessoaJuridicaCnpjEmailNome(string? cnpj, string? email, string? nome)
        {
            try
            {
                var pessoa = await _unitOfWork.PessoaRepository.ConsultarPorCnpjEmailNome(cnpj, email, nome);

                if (pessoa == null)
                    throw new ApplicationException("Pessoa não encontrada.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                return _mapper.Map<PessoaJuridicaResponseDto>(pessoa);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<PessoaJuridicaResponseDto>> ConsultarPessoaJuridica(string? nome)
        {
            try
            {
                var pessoaJuridica = await _unitOfWork.PessoaRepository.GetPessoasJuridicaComRelacionamentosAsync(nome);
                var response = _mapper.Map<List<PessoaJuridicaResponseDto>>(pessoaJuridica);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<PessoaJuridicaResponseDto> ConsultarPessoaJuridicaPorId(Guid? idPessoa)
        {
            if (idPessoa is null || idPessoa == Guid.Empty)
                throw new ApplicationException("O Id esta vazio ou em branco, por favor verifique novamente.");

            try
            {
                var pessoasFisicas = await _unitOfWork.PessoaRepository.GetPessoasJuridicaComIdRelacionamentosAsync(idPessoa.Value);
                var response = _mapper.Map<PessoaJuridicaResponseDto>(pessoasFisicas);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<PessoaJuridicaResponseDto>> ConsultarTodasPessoaJuridica()
        {
            try
            {
                var pessoaJuridica = await _unitOfWork.PessoaRepository.GetPessoasTodasJuridicaComRelacionamentosAsync();
                var response = _mapper.Map<List<PessoaJuridicaResponseDto>>(pessoaJuridica);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<PessoaFisicaUpdateRequestDto> AlterarPessoaFisica(Guid id, PessoaFisicaUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Recuperar a pessoa
                var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(id);
                if (pessoa == null)
                    throw new ApplicationException("Pessoa não encontrada para edição.");

                // Buscar dados antes da alteração
                var pessoaAntes = await _unitOfWork.PessoaRepository.GetPessoasFisicasComIdRelacionamentosAsync(id);

                var dadosAntes = new
                {
                    pessoaAntes.Nome,
                    pessoaAntes.Cpf,
                    pessoaAntes.Rg,
                    pessoaAntes.Expeditor,
                    pessoaAntes.Profissao,
                    pessoaAntes.Email,
                    pessoaAntes.Telefone,
                    Sexo = pessoaAntes.Sexo?.NomeSexo,
                    Usuario = pessoaAntes.Usuario != null ? new
                    {
                        pessoaAntes.Usuario.IdUsuario,
                        pessoaAntes.Usuario.Login,
                        pessoaAntes.Usuario.Pessoa.Nome,
                    } : null,
                    Endereco = pessoaAntes.Endereco != null ? new
                    {
                        pessoaAntes.Endereco.Logradouro,
                        pessoaAntes.Endereco.Numero,
                        pessoaAntes.Endereco.Bairro,
                        pessoaAntes.Endereco.Localidade,
                        pessoaAntes.Endereco.Uf,
                        pessoaAntes.Endereco.Cep
                    } : null,
                    pessoaAntes.DTAtualizacao
                };

                pessoa.DTAtualizacao = DateTime.Now;

                // Aplicar alterações
                _mapper.Map(request, pessoa);
                await _unitOfWork.PessoaRepository.UpdateAsync(pessoa);

                // Atualizar endereço (se necessário)
                if (request.Endereco != null)
                {
                    var enderecoExistente = await _unitOfWork.EnderecoRepository.GetByPessoaIdAsync(pessoa.IdPessoa);
                    if (enderecoExistente != null)
                    {
                        _mapper.Map(request.Endereco, enderecoExistente);
                        await _unitOfWork.EnderecoRepository.UpdateAsync(enderecoExistente);
                    }
                }

                // Buscar novamente para montar os dados depois
                var pessoaDepois = await _unitOfWork.PessoaRepository.GetPessoasFisicasComIdRelacionamentosAsync(id);

                var dadosDepois = new
                {
                    pessoaDepois.Nome,
                    pessoaDepois.Cpf,
                    pessoaDepois.Rg,
                    pessoaDepois.Expeditor,
                    pessoaDepois.Profissao,
                    pessoaDepois.Email,
                    pessoaDepois.Telefone,
                    Sexo = pessoaDepois.Sexo?.NomeSexo,
                    Usuario = pessoaDepois.Usuario != null ? new
                    {
                        pessoaDepois.Usuario.IdUsuario,
                        pessoaDepois.Usuario.Login,
                        pessoaDepois.Usuario.Pessoa.Nome,
                    } : null,
                    Endereco = pessoaDepois.Endereco != null ? new
                    {
                        pessoaDepois.Endereco.Logradouro,
                        pessoaDepois.Endereco.Numero,
                        pessoaDepois.Endereco.Bairro,
                        pessoaDepois.Endereco.Localidade,
                        pessoaDepois.Endereco.Uf,
                        pessoaDepois.Endereco.Cep
                    } : null,
                    pessoaDepois.DTAtualizacao
                };
                if (pessoa.IdPessoa == null)
                    throw new ApplicationException("Id da pessoa está nulo. Verifique se a pessoa foi carregada corretamente.");

                if (request.IdUsuario == null)
                    throw new ApplicationException("Id do usuário está nulo. Verifique se está sendo enviado corretamente.");

                // Criar histórico
                var historico = new PessoaHistorico
                {
                    IdHistoricoPessoa = Guid.NewGuid(),
                    IdPessoa = pessoa.IdPessoa!.Value,
                    IdUsuario = request.IdUsuario!.Value,// Você pode incluir isso no DTO ou recuperar do contexto
                    DataAlteracao = DateTime.Now,
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonConvert.SerializeObject(dadosAntes),
                    DadosDepois = JsonConvert.SerializeObject(dadosDepois)
                };

                await _unitOfWork.PessoaHistoricoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<PessoaFisicaUpdateRequestDto>(pessoaDepois);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<PessoaJuridicaUpdateRequestDto> AlterarPessoaJuridica(Guid id, PessoaJuridicaUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Recuperar a pessoa
                var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(id);
                if (pessoa == null)
                    throw new ApplicationException("Pessoa não encontrada para edição.");

                // Buscar dados antes da alteração
                var pessoaAntes = await _unitOfWork.PessoaRepository.GetPessoasJuridicaComIdRelacionamentosAsync(id);

                var dadosAntes = new
                {
                    pessoaAntes.Nome,
                    pessoaAntes.Cnpj,
                    pessoaAntes.InscricaoMunicipal,
                    pessoaAntes.InscricaoEstadual,
                    pessoaAntes.Email,
                    pessoaAntes.Telefone,
                    Endereco = pessoaAntes.Endereco != null ? new
                    {
                        pessoaAntes.Endereco.Logradouro,
                        pessoaAntes.Endereco.Numero,
                        pessoaAntes.Endereco.Bairro,
                        pessoaAntes.Endereco.Localidade,
                        pessoaAntes.Endereco.Uf,
                        pessoaAntes.Endereco.Cep
                    } : null,
                    pessoaAntes.DTAtualizacao
                };
                pessoa.DTAtualizacao = DateTime.Now;

                // Aplicar alterações
                _mapper.Map(request, pessoa);
                await _unitOfWork.PessoaRepository.UpdateAsync(pessoa);

                // Atualizar endereço (se necessário)
                if (request.Endereco != null)
                {
                    var enderecoExistente = await _unitOfWork.EnderecoRepository.GetByPessoaIdAsync(pessoa.IdPessoa);
                    if (enderecoExistente != null)
                    {
                        _mapper.Map(request.Endereco, enderecoExistente);
                        await _unitOfWork.EnderecoRepository.UpdateAsync(enderecoExistente);
                    }
                }

                // Buscar novamente para montar os dados depois
                var pessoaDepois = await _unitOfWork.PessoaRepository.GetPessoasJuridicaComIdRelacionamentosAsync(id);

                var dadosDepois = new
                {
                    pessoaDepois.Nome,
                    pessoaDepois.Cnpj,
                    pessoaDepois.InscricaoMunicipal,
                    pessoaDepois.InscricaoEstadual,
                    pessoaDepois.Email,
                    pessoaDepois.Telefone,

                    Endereco = pessoaDepois.Endereco != null ? new
                    {
                        pessoaDepois.Endereco.Logradouro,
                        pessoaDepois.Endereco.Numero,
                        pessoaDepois.Endereco.Bairro,
                        pessoaDepois.Endereco.Localidade,
                        pessoaDepois.Endereco.Uf,
                        pessoaDepois.Endereco.Cep
                    } : null,
                    pessoaDepois.DTAtualizacao
                };
                if (pessoa.IdPessoa == null)
                    throw new ApplicationException("Id da pessoa está nulo. Verifique se a pessoa foi carregada corretamente.");

                if (request.IdUsuario == null)
                    throw new ApplicationException("Id do usuário está nulo. Verifique se está sendo enviado corretamente.");


                // Criar histórico
                var historico = new PessoaHistorico
                {
                    IdHistoricoPessoa = Guid.NewGuid(),
                    IdPessoa = pessoa.IdPessoa!.Value,
                    IdUsuario = request.IdUsuario!.Value,// Você pode incluir isso no DTO ou recuperar do contexto
                    DataAlteracao = DateTime.Now,
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonConvert.SerializeObject(dadosAntes),
                    DadosDepois = JsonConvert.SerializeObject(dadosDepois)
                };

                await _unitOfWork.PessoaHistoricoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<PessoaJuridicaUpdateRequestDto>(pessoaDepois);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        public async Task<PagedResult<PessoaJuridicaResponseDto>> ConsultarPessoaJuridicaCompletaComPaginacaoAsync(int pageNumber, int pageSize, string? searchTerm = null)

        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.PessoaRepository
                    .GetPessoaJuridicaCompletaComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<PessoaJuridicaResponseDto>
                    {
                        Items = new List<PessoaJuridicaResponseDto>(),
                        TotalCount = 0,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }

                return paged;
            }
            catch (InvalidOperationException)
            {
                // propaga exceção específica
                throw;
            }
            catch (Exception ex)
            {
                // mantém log/throw
                throw new ApplicationException("Erro ao consultar o Atendimento.", ex);
            }
        }
    }
}

