using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Security;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Dtos.Usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using ProconApp.Domain.Validations;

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
        public async Task<UsuarioResponseDto> Criar(string? cpf, string? email, string? nome, UsuarioRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1. Validar se a pessoa existe
                var pessoaExistente = await _unitOfWork.PessoaRepository.ConsultarPorCpfEmailNome(cpf, email, nome);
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
                usuario.DatatCadastro = DateTime.Now;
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
                {
                    throw new ApplicationException("Nenhum usuário encontrado.");
                }

                var response = _mapper.Map<List<UsuarioResponseDto>>(usuarios);
                return response;
            }
            catch (Exception ex)
            {
                // Não necessário rollback se não for operação de escrita
                throw new ApplicationException("Erro ao consultar os usuários.", ex);
            }
        }

        public async Task<UsuarioUpdateRequestDto> AlterarUsuario(Guid idPesoa, UsuarioUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region 1 Recuperar o usuário com os relacionamentos
                var usuario = await _unitOfWork.UsuarioRepository
                    .GetUsuarioComGrupoSetoresAsync(idPesoa);

                if (usuario == null)
                    throw new ApplicationException("Usuário não encontrado para edição.");
                #endregion

                usuario.DatatAtualizacao = DateTime.Now;

                #region 2  Atualiza os dados básicos do usuário
                _mapper.Map(request, usuario);
                #endregion

                #region 3 Adiciona os novos GrupoAcessos caso precise
                foreach (var grupoDto in request.GrupoSetores)
                {
                    var grupo = new GrupoSetores
                    {
                        IdUsuario = usuario.IdPessoa,
                        IdSetor = grupoDto.IdSetor,
                        // IdNivel = grupoDto.IdNivel
                    };
                    usuario.GrupoSetores.Add(grupo);
                }
                #endregion
                #region 4 Atualiza usuario
                await _unitOfWork.UsuarioRepository.UpdateAsync(usuario);
                await _unitOfWork.CommitAsync();

                #endregion
                #region 6 Retorna os dados atualizado
                var response = _mapper.Map<UsuarioUpdateRequestDto>(usuario);
                return response;
                #endregion
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<AutenticarUsuarioResponseDto> AutenticarUsuario(AutenticarUsuarioRequestDto request)
        {
            try
            {
                #region 1 Consultar o usuário no banco de dadosatravés do email e da senha
                var usuario = await _unitOfWork.UsuarioRepository.GetUsuarioLoginAndSenha(request.Login,
                    CryptoHelper.SHA256Encrypt(request.Senha));
                #endregion
                #region 2 verificando se o usuário não foi encontrado
                if (usuario == null)
                    throw new ApplicationException("Usuário não encontrado.");
                #endregion
                // Aqui você geraria o token JWT (exemplo simplificado)
                // var token = _jwtTokenService.GenerateToken(usuario);

                var response = new AutenticarUsuarioResponseDto
                {
                    IdUsuario = usuario.IdUsuario,

                    Login = usuario.Login,
                    DataHoraAcesso = DateTime.Now,
                    DataHoraExpiracao = _jwtTokenService.GenerateExpirationDate(),
                    AccessToken = _jwtTokenService.GenerateToken(usuario),
                    NomeUsuario = usuario.Pessoa?.Nome, // Aqui assume que a navegação está como PessoaFisica
                    Sexo = usuario.Pessoa?.Sexo?.NomeSexo,
                    Nivel = usuario.GrupoNiveis
                  
                .Select(gn => new NivelResponseDto
                {
                    IdNivel = gn.Niveis.IdNivel,
                    NomeNivel = gn.Niveis.NomeNivel,

                }).ToList()
                };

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
