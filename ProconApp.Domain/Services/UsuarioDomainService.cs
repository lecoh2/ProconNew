using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Security;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.Fotos;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using ProconApp.Domain.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class UsuarioDomainService : IUsuarioDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IJwtTokenService _jwtTokenService;
        public UsuarioDomainService(IUnitOfWork unitOfWork, IMapper mapper, IJwtTokenService jwtTokenService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<UsuarioResponseDto> Criar(UsuarioRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1. Validar se a pessoa existe
                var pessoaExistente = await _unitOfWork.PessoaRepository.GetById(request.IdPessoa);
                if (pessoaExistente == null)
                    throw new ApplicationException("Não é possível efetuar o cadastro. Dados informados não existem. Cadastre a pessoa primeiro.");
                #endregion
                #region 2. Verificar se já existe um usuário vinculado a essa pessoa
                var usuarioExistente = await _unitOfWork.UsuarioRepository.GetById(pessoaExistente.IdPessoa.Value);
                if (usuarioExistente != null)
                    throw new ApplicationException("Já existe um usuário vinculado a essa pessoa.");
                #endregion
                #region 3. Mapear request para entidade e definir propriedades adicionais
                var usuario = _mapper.Map<Usuario>(request);
                usuario.IdUsuario = Guid.NewGuid();
                #region 4. Validar usuário com FluentValidation
                var validator = new UsuarioValidator();
                var result = validator.Validate(usuario);
                if (!result.IsValid)
                {
                    var erros = string.Join("; ", result.Errors.Select(e => e.ErrorMessage));
                    throw new ValidationException(erros);
                }
                #endregion
                usuario.Senha = CryptoHelper.SHA256Encrypt(usuario.Senha);
                usuario.DataCadastro = DateTime.Now;
                usuario.Status = Status.Ativo;
                usuario.IdPessoa = pessoaExistente.IdPessoa.Value;
                #endregion

                #region  5. Verificar se o login/email já existe
                if (await _unitOfWork.UsuarioRepository.VerifyLogin(usuario.Login))
                    throw new ApplicationException("O email informado já está cadastrado, tente outro.");
                #endregion
                #region 6. Adicionar o usuário
                await _unitOfWork.UsuarioRepository.AddAsync(usuario);
                #endregion
                #region 7. Adicionar vínculos de grupo de acesso e níveis
                foreach (var grupos in request.GrupoSetores)
                {
                    var grupoSetores = new GrupoSetores
                    {
                        IdUsuario = usuario.IdUsuario,
                        IdSetor = grupos.IdSetor,
                        //  IdNivel = grupo.IdNivel
                    };
                    //  grupoAcesso = _mapper.Map<GrupoAcesso>(request);
                    // await _unitOfWork.GrupoAcessoRepository.AddAsync(grupoAcesso);
                }
                ;
                foreach (var grupon in request.GrupoNiveis)
                {
                    var grupoNiveis = new GrupoNiveis
                    {
                        IdUsuario = usuario.IdUsuario,
                        IdNivel = grupon.IdNivel,
                        //  IdNivel = grupo.IdNivel
                    };
                    //  grupoAcesso = _mapper.Map<GrupoAcesso>(request);
                    // await _unitOfWork.GrupoAcessoRepository.AddAsync(grupoAcesso);
                }
                ;
                #endregion
                #region 8. Commit e retorno
                await _unitOfWork.UsuarioRepository.AddAsync(usuario);
                await _unitOfWork.CommitAsync();
                var response = _mapper.Map<UsuarioResponseDto>(usuario);
                return response;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar o usuário.", ex);
            }
            #endregion
        }
        public async Task<List<UsuarioResponseDto>> ConsultarUsuarios()
        {
            try
            {
                var usuarios = await _unitOfWork.UsuarioRepository.GetUsuariosComRelacionamentosAsync();

                if (usuarios == null || !usuarios.Any())
                    throw new ApplicationException("Nenhum usuário encontrado.");

                // Projeção direta para DTO evitando ciclos
                var response = usuarios.Select(u => new UsuarioResponseDto
                {
                    IdUsuario = u.IdUsuario,
                    Login = u.Login,
                    NomeUsuario = u.Pessoa != null ? u.Pessoa.Nome : null, // nome da pessoa
                    IdPessoa = u.Pessoa != null && u.Pessoa.IdPessoa.HasValue ? u.Pessoa.IdPessoa.Value : Guid.Empty,

                    DataCadastro = u.DataCadastro,
                    DataAtualizacao = u.DataAtualizacao,
                    Status = u.Status,
                    GrupoSetores = u.GrupoSetores.Select(gs => new GrupoSetoresResponseDto
                    {
                        IdSetor = gs.Setor.IdSetor,
                        NomeSetor = gs.Setor.NomeSetor
                    }).ToList(),
                    GrupoNiveis = u.GrupoNiveis.Select(gn => new GrupoNiveisResponseDto
                    {
                        IdNivel = gn.Niveis.IdNivel,
                        NomeNivel = gn.Niveis.NomeNivel
                    }).ToList()
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erro ao consultar os usuários.", ex);
            }
        }
        public async Task<UsuarioUpdateRequestDto> AlterarUsuario(Guid idPesoa, UsuarioUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Recupera usuário
                var usuario = await _unitOfWork.UsuarioRepository.GetUsuarioComGrupoSetoresAsync(idPesoa);
                if (usuario == null)
                    throw new ApplicationException("Usuário não encontrado para edição.");

                #region 4. Validar usuário com FluentValidation

                #endregion
                _mapper.Map(request, usuario);
                usuario.Senha = CryptoHelper.SHA256Encrypt(usuario.Senha);
                usuario.DataAtualizacao = DateTime.Now;

                // Atualiza apenas os campos básicos


                // Salva no banco
                await _unitOfWork.UsuarioRepository.UpdateAsync(usuario);
                await _unitOfWork.CommitAsync();

                // Retorna DTO atualizado
                return _mapper.Map<UsuarioUpdateRequestDto>(usuario);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        // public async Task<AutenticarUsuarioResponseDto> AutenticarUsuario(
        //AutenticarUsuarioRequestDto request,
        //string ip,
        //string userAgent)
        // {
        //     if (request == null)
        //         throw new ApplicationException("Requisição inválida.");

        //     await _unitOfWork.BeginTransactionAsync();

        //     try
        //     {
        //         // 🔹 1. Consultar usuário no banco
        //         var usuario = await _unitOfWork.UsuarioRepository.GetUsuarioLoginAndSenha(
        //             request.Login,
        //             CryptoHelper.SHA256Encrypt(request.Senha)
        //         );

        //         // 🔹 2. Se não encontrou o usuário
        //         if (usuario == null)
        //         {
        //             var historicoFalha = new LoginHistory
        //             {
        //                 IdLoginHistory = Guid.NewGuid(),
        //                 //IdUsuario = string.Empty,  // ⚠️ Agora pode ser nulo
        //                 DataHoraAcesso = DateTime.Now,
        //                 IpAcesso = ip,
        //                 UserAgent = userAgent,
        //                 Sucesso = false,
        //                 Mensagem = "Falha ao autenticar: usuário não encontrado."
        //             };

        //             await _unitOfWork.LoginHistoryRepository.AddAsync(historicoFalha);
        //             await _unitOfWork.CommitAsync();

        //             throw new ApplicationException("Usuário não encontrado.");
        //         }

        //         // 🔹 3. Verificar senha incorreta
        //         if (usuario.Senha != CryptoHelper.SHA256Encrypt(request.Senha))
        //         {
        //             var historicoFalha = new LoginHistory
        //             {
        //                 IdLoginHistory = Guid.NewGuid(),
        //                 IdUsuario = usuario.IdUsuario, // ✅ Usuário existe aqui
        //                 DataHoraAcesso = DateTime.Now,
        //                 IpAcesso = ip,
        //                 UserAgent = userAgent,
        //                 Sucesso = false,
        //                 Mensagem = "Falha ao autenticar: senha incorreta."
        //             };

        //             await _unitOfWork.LoginHistoryRepository.AddAsync(historicoFalha);
        //             await _unitOfWork.CommitAsync();

        //             throw new ApplicationException("Senha incorreta.");
        //         }

        //         // 🔹 4. Login bem-sucedido
        //         var response = new AutenticarUsuarioResponseDto
        //         {
        //             IdUsuario = usuario.IdUsuario,
        //             Login = usuario.Login,
        //             DataHoraAcesso = DateTime.Now,
        //             DataHoraExpiracao = _jwtTokenService.GenerateExpirationDate(),
        //             AccessToken = _jwtTokenService.GenerateToken(usuario),
        //             NomeUsuario = usuario.Pessoa?.Nome,
        //             Sexo = usuario.Pessoa?.Sexo?.NomeSexo,
        //             Nivel = usuario.GrupoNiveis.Select(gn => new NivelResponseDto
        //             {
        //                 IdNivel = gn.Niveis.IdNivel,
        //                 NomeNivel = gn.Niveis.NomeNivel
        //             }).ToList()
        //         };

        //         // 🔹 Registrar login com sucesso
        //         var loginSucesso = new LoginHistory
        //         {
        //             IdLoginHistory = Guid.NewGuid(),
        //             IdUsuario = usuario.IdUsuario,
        //             IpAcesso = ip,
        //             UserAgent = userAgent,
        //             DataHoraAcesso = DateTime.Now,
        //             Sucesso = true,
        //             Mensagem = "Login efetuado com sucesso."
        //         };

        //         await _unitOfWork.LoginHistoryRepository.AddAsync(loginSucesso);
        //         await _unitOfWork.CommitAsync();

        //         return response;
        //     }
        //     catch
        //     {
        //         await _unitOfWork.RollbackAsync();
        //         throw;
        //     }
        // }
        public async Task<AutenticarUsuarioResponseDto> AutenticarUsuario(
    AutenticarUsuarioRequestDto request,
    string ip,
    string userAgent)
        {
            if (request == null)
                throw new ApplicationException("Requisição inválida.");

            // Delay aleatório para mitigar timing attacks / brute force
            var rnd = new Random();
            await Task.Delay(rnd.Next(500, 1001)); // 500..1000 ms

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1) Buscar usuário apenas pelo login (sem senha)
                var usuario = await _unitOfWork.UsuarioRepository.GetUsuarioByLoginAsync(request.Login?.Trim());

                // 2) Se o usuário não existe -> registrar tentativa em FailedLoginAttempt (sem FK) e retornar genérico
                if (usuario == null)
                {
                    var failedAttempt = new FailedLoginAttempt
                    {
                        IdFailedLoginAttempt = Guid.NewGuid(),
                        IdUsuario = null,
                        Login = request.Login ?? string.Empty,
                        IpAcesso = ip,
                        UserAgent = userAgent,
                        DataHora = DateTime.UtcNow,
                        Mensagem = "Usuário não encontrado."
                    };

                    await _unitOfWork.FailedLoginAttemptRepository.AddAsync(failedAttempt);
                    await _unitOfWork.CommitAsync(); // persiste apenas o failedAttempt

                    throw new ApplicationException("Credenciais inválidas.");
                }

                // 3) Se o usuário estiver bloqueado, retorne mensagem específica (não tente gravar LoginHistory com FK nesta rota)
                if (usuario.Status == Status.Bloqueado)
                {
                    // opcional: registrar um failedAttempt sem FK para auditoria
                    var failedAttemptBlocked = new FailedLoginAttempt
                    {
                        IdFailedLoginAttempt = Guid.NewGuid(),
                        IdUsuario = usuario.IdUsuario,
                        Login = request.Login ?? string.Empty,
                        IpAcesso = ip,
                        UserAgent = userAgent,
                        DataHora = DateTime.UtcNow,
                        Mensagem = "Tentativa de login em conta bloqueada."
                    };

                    await _unitOfWork.FailedLoginAttemptRepository.AddAsync(failedAttemptBlocked);
                    await _unitOfWork.CommitAsync();

                    throw new ApplicationException("Conta bloqueada. Contate o administrador.");
                }

                // 4) Verifica a senha
                var senhaCriptografada = CryptoHelper.SHA256Encrypt(request.Senha);
                var senhaValida = usuario.Senha == senhaCriptografada;

                if (!senhaValida)
                {
                    // registrar LoginHistory (com FK — usuário existe)
                    var historicoFalha = new LoginHistory
                    {
                        IdLoginHistory = Guid.NewGuid(),
                        IdUsuario = usuario.IdUsuario,
                        DataHoraAcesso = DateTime.UtcNow,
                        IpAcesso = ip,
                        UserAgent = userAgent,
                        Sucesso = false,
                        Mensagem = "Falha ao autenticar: senha incorreta."
                    };
                    await _unitOfWork.LoginHistoryRepository.AddAsync(historicoFalha);

                    // registrar FailedLoginAttempt (sem dependência de FK para auditoria e contagem)
                    var failedAttempt = new FailedLoginAttempt
                    {
                        IdFailedLoginAttempt = Guid.NewGuid(),
                        IdUsuario = usuario.IdUsuario,
                        Login = request.Login ?? string.Empty,
                        IpAcesso = ip,
                        UserAgent = userAgent,
                        DataHora = DateTime.UtcNow,
                        Mensagem = "Senha incorreta."
                    };
                    await _unitOfWork.FailedLoginAttemptRepository.AddAsync(failedAttempt);

                    // persiste as tentativas
                    await _unitOfWork.CommitAsync();

                    // 6) Verificar número de tentativas falhas e bloquear se >= 3
                    var totalFailed = await _unitOfWork.FailedLoginAttemptRepository
                        .CountRecentFailedAttemptsByUserAsync(usuario.IdUsuario);

                    if (totalFailed >= 3)
                    {
                        usuario.Status = Status.Bloqueado;
                        usuario.DataAtualizacao = DateTime.UtcNow;
                        await _unitOfWork.UsuarioRepository.UpdateAsync(usuario);

                        var bloqueioHistory = new LoginHistory
                        {
                            IdLoginHistory = Guid.NewGuid(),
                            IdUsuario = usuario.IdUsuario,
                            DataHoraAcesso = DateTime.UtcNow,
                            IpAcesso = ip,
                            UserAgent = userAgent,
                            Sucesso = false,
                            Mensagem = "Usuário bloqueado após múltiplas tentativas inválidas."
                        };
                        await _unitOfWork.LoginHistoryRepository.AddAsync(bloqueioHistory);

                        await _unitOfWork.CommitAsync();
                    }

                    // Mensagem genérica para o cliente
                    throw new ApplicationException("Credenciais inválidas.");
                }

                // 7) Se chegou aqui, senha válida -> login bem-sucedido
                var response = new AutenticarUsuarioResponseDto
                {
                    IdUsuario = usuario.IdUsuario,
                    Login = usuario.Login,
                    DataHoraAcesso = DateTime.UtcNow,
                    DataHoraExpiracao = _jwtTokenService.GenerateExpirationDate(),
                    AccessToken = _jwtTokenService.GenerateToken(usuario),
                    NomeUsuario = usuario.Pessoa?.Nome ?? string.Empty,
                    Sexo = usuario.Pessoa?.Sexo?.NomeSexo,
                    Nivel = (usuario.GrupoNiveis ?? Enumerable.Empty<GrupoNiveis>())
                        .Select(gn => new NivelResponseDto
                        {
                            IdNivel = gn.Niveis?.IdNivel ?? Guid.Empty,
                            NomeNivel = gn.Niveis?.NomeNivel ?? string.Empty
                        }).ToList()
                };

                // 8) Registrar LoginHistory (sucesso)
                var loginSucesso = new LoginHistory
                {
                    IdLoginHistory = Guid.NewGuid(),
                    IdUsuario = usuario.IdUsuario,
                    IpAcesso = ip,
                    UserAgent = userAgent,
                    DataHoraAcesso = DateTime.UtcNow,
                    Sucesso = true,
                    Mensagem = "Login efetuado com sucesso."
                };
                await _unitOfWork.LoginHistoryRepository.AddAsync(loginSucesso);

                // 9) Limpar tentativas falhas do usuário (opcional, mantém histórico mas marca/limpa)
                await _unitOfWork.FailedLoginAttemptRepository.ClearFailedAttemptsForUserAsync(usuario.IdUsuario);

                await _unitOfWork.CommitAsync();

                return response;
            }
            catch (ApplicationException)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro interno no servidor.", ex);
            }
        }

        public async Task<UsuarioResponseDto> ConsultarUsuarios(Guid id)
        {
            try
            {
                var u = await _unitOfWork.UsuarioRepository.GetUsuariosComRelacionamentosAsync(id);

                if (u == null)
                    throw new ApplicationException("Usuário não encontrado.");

                var response = new UsuarioResponseDto
                {
                    IdUsuario = u.IdUsuario,
                    Login = u.Login,
                    NomeUsuario = u.Pessoa?.Nome,
                    IdPessoa = u.Pessoa?.IdPessoa ?? Guid.Empty,
                    DataCadastro = u.DataCadastro,
                    DataAtualizacao = u.DataAtualizacao,
                    Status = u.Status,
                    GrupoSetores = u.GrupoSetores.Select(gs => new GrupoSetoresResponseDto
                    {
                        IdSetor = gs.Setor.IdSetor,
                        NomeSetor = gs.Setor.NomeSetor
                    }).ToList(),
                    GrupoNiveis = u.GrupoNiveis.Select(gn => new GrupoNiveisResponseDto
                    {
                        IdNivel = gn.Niveis.IdNivel,
                        NomeNivel = gn.Niveis.NomeNivel
                    }).ToList()
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erro ao consultar o usuário.", ex);
            }
        }

        public async Task<UsuarioResponseDto> ConsultarUsuariosPerfil(Guid id)
        {
            try
            {
                var u = await _unitOfWork.UsuarioRepository.GetUsuariosComRelacionamentosPerfilAsync(id);

                if (u == null)
                    throw new ApplicationException("Usuário não encontrado.");

                var response = new UsuarioResponseDto
                {
                    IdUsuario = u.IdUsuario,
                    Login = u.Login,
                    NomeUsuario = u.Pessoa?.Nome,
                    Email = u.Pessoa.Email,
                    IdPessoa = u.Pessoa?.IdPessoa ?? Guid.Empty,
                    DataCadastro = u.DataCadastro,
                    Genero=u.Pessoa.Sexo.NomeSexo,
                    Telefone=u.Pessoa.Telefone,
                    Endereco = u.Pessoa.Endereco.Logradouro + ", " + u.Pessoa.Endereco.Numero + u.Pessoa.Endereco.Complemento + ", " + u.Pessoa.Endereco.Bairro + ", " + u.Pessoa.Endereco.Localidade +
                    ", " + u.Pessoa.Endereco.Uf + " - CEP: " + u.Pessoa.Endereco.Cep,
                    DataAtualizacao = u.DataAtualizacao,
                    Fotos = u.Fotos != null ? new FotosResponseDto
                    {
                        IdFoto = u.Fotos.IdFoto ?? Guid.Empty,
                        IdUsuario = u.Fotos.IdUsuario ?? Guid.Empty,
                        FotoNome = u.Fotos.FotoNome,   // <-- aqui era Foto antes
                        FileUrl = u.Fotos.FileUrl      // <-- caminho que Angular vai usar
                    } : null,
                    Status = u.Status,
                    GrupoSetores = u.GrupoSetores.Select(gs => new GrupoSetoresResponseDto
                    {
                        IdSetor = gs.Setor.IdSetor,
                        NomeSetor = gs.Setor.NomeSetor
                    }).ToList(),
                    GrupoNiveis = u.GrupoNiveis.Select(gn => new GrupoNiveisResponseDto
                    {
                        IdNivel = gn.Niveis.IdNivel,
                        NomeNivel = gn.Niveis.NomeNivel
                    }).ToList()
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erro ao consultar o usuário.", ex);
            }
        }

        public async Task<List<UsuarioAtendimentoPorMesDto>> ConsultarGraficoUsuariosEstagiarios()
        {
            // Obtém os dados já agrupados por mês e usuário
            var dados = await _unitOfWork.UsuarioRepository.GetAtendimentosEstagiariosPorMesAsync();

            // Lista de todos os meses
            var meses = Enumerable.Range(1, 12);

            // Lista de usuários distintos (NomePessoaFisica)
            var usuarios = dados
                .Select(d => new { d.IdUsuario, d.NomeUsuario })
                .Distinct()
                .ToList();

            var resultado = new List<UsuarioAtendimentoPorMesDto>();

            foreach (var usuario in usuarios)
            {
                foreach (var mes in meses)
                {
                    var item = dados.FirstOrDefault(d => d.Mes == mes && d.IdUsuario == usuario.IdUsuario);
                    resultado.Add(new UsuarioAtendimentoPorMesDto
                    {
                        Mes = mes,
                        NomeUsuario = usuario.NomeUsuario,
                        QuantidadeAtendimentos = item?.QuantidadeAtendimentos ?? 0
                    });
                }
            }

            return resultado;
        }
        public async Task<List<UsuarioAtendimentoPorMesDto>> ConsultarGraficoUsuariosEstagiariosAnual()
        {
            // Obtém os dados totais do ano (sem agrupar por mês)
            var dados = await _unitOfWork.UsuarioRepository.GetAtendimentosEstagiariosPorAnoAsync();

            // Lista de usuários distintos (NomePessoaFisica)
            var usuarios = dados
                .Select(d => new { d.IdUsuario, d.NomeUsuario })
                .Distinct()
                .ToList();

            var resultado = new List<UsuarioAtendimentoPorMesDto>();

            foreach (var usuario in usuarios)
            {
                var item = dados.FirstOrDefault(d => d.IdUsuario == usuario.IdUsuario);

                resultado.Add(new UsuarioAtendimentoPorMesDto
                {
                    IdUsuario = usuario.IdUsuario,
                    NomeUsuario = usuario.NomeUsuario,
                    QuantidadeAtendimentos = item?.QuantidadeAtendimentos ?? 0
                });
            }

            return resultado;
        }


    }
}

