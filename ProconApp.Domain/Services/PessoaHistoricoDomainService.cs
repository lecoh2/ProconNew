using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Services
{
    public class PessoaHistoricoDomainService : IPessoaHistoricoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public PessoaHistoricoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PessoaHistoricoResponseDto>> ConsultarPessoaHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.PessoaHistoricoRepository.GetPessoaFisicaHistoricoComRelacionamentosAsync(id);

                var response = historicos.Select(h =>
                {
                    var pessoaFisica = h.Pessoa as PessoaFisica;  // Declara aqui

                    var dto = new PessoaHistoricoResponseDto
                    {
                        IdHistoricoPessoa = h.IdHistoricoPessoa,
                        IdPessoa = h.IdPessoa,
                        IdUsuario = h.IdUsuario,
                        DataAlteracao = h.DataAlteracao,
                        Observacoes = h.Observacoes,
                        DadosAntes = h.DadosAntes,
                        DadosDepois = h.DadosDepois,
                        DadosAntesObj = string.IsNullOrEmpty(h.DadosAntes) ? null :
                            JsonSerializer.Deserialize<Dictionary<string, object>>(h.DadosAntes),
                        DadosDepoisObj = string.IsNullOrEmpty(h.DadosDepois) ? null :
                            JsonSerializer.Deserialize<Dictionary<string, object>>(h.DadosDepois),

                        Usuario = h.Usuario is not null ? new UsuarioResponseDto
                        {
                            IdUsuario = h.Usuario.IdUsuario,
                            Login = h.Usuario.Login,
                            NomeUsuario = h.Usuario.Pessoa?.Nome

                        } : null,

                        PessoaFisica = pessoaFisica != null ? new PessoaFisicaResponseDto
                        {
                            IdPessoa = pessoaFisica.IdPessoa.Value,
                            Nome = pessoaFisica.Nome,
                            Cpf = pessoaFisica.Cpf,
                            Rg = pessoaFisica.Rg,
                            Expeditor = pessoaFisica.Expeditor,
                            Email = pessoaFisica.Email,
                            Telefone = pessoaFisica.Telefone
                        } : null,

                        Sexo = pessoaFisica != null && pessoaFisica.Sexo != null ? new SexoResponseDto
                        {
                            IdSexo = pessoaFisica.Sexo.IdSexo,
                            NomeSexo = pessoaFisica.Sexo.NomeSexo
                        } : null,

                        Endereco = pessoaFisica != null && pessoaFisica.Endereco != null ? new EnderecoResponseDto
                        {
                            Logradouro = pessoaFisica.Endereco.Logradouro,
                            Numero = pessoaFisica.Endereco.Numero,
                            Bairro = pessoaFisica.Endereco.Bairro,
                            Localidade = pessoaFisica.Endereco.Localidade,
                            Uf = pessoaFisica.Endereco.Uf,
                            Cep = pessoaFisica.Endereco.Cep
                        } : null,
                    };

                    return dto;
                }).ToList();


                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
      

        public async Task<List<PessoaJuridicaHistoricoResponseDto>> ConsultarPessoaJuridicaHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.PessoaHistoricoRepository.GetPessoaJuridicaHistoricoComRelacionamentosAsync(id);

                var response = historicos.Select(h =>
                {
                    var pessoaJuridica = h.Pessoa as PessoaJuridica;  // Declara aqui

                    var dto = new PessoaJuridicaHistoricoResponseDto
                    {
                        IdHistoricoPessoa = h.IdHistoricoPessoa,
                        IdPessoa = h.IdPessoa,
                        IdUsuario = h.IdUsuario,
                        DataAlteracao = h.DataAlteracao,
                        Observacoes = h.Observacoes,
                        DadosAntes = h.DadosAntes,
                        DadosDepois = h.DadosDepois,
                        DadosAntesObj = string.IsNullOrEmpty(h.DadosAntes) ? null :
                            JsonSerializer.Deserialize<Dictionary<string, object>>(h.DadosAntes),
                        DadosDepoisObj = string.IsNullOrEmpty(h.DadosDepois) ? null :
                            JsonSerializer.Deserialize<Dictionary<string, object>>(h.DadosDepois),

                        Usuario = h.Usuario is not null ? new UsuarioResponseDto
                        {
                            IdUsuario = h.Usuario.IdUsuario,
                            Login = h.Usuario.Login,
                            NomeUsuario = h.Usuario.Pessoa?.Nome
                        } : null,

                        PessoaJuridica = pessoaJuridica != null ? new PessoaJuridicaResponseDto
                        {
                            IdPessoa = pessoaJuridica.IdPessoa.Value,
                            Nome = pessoaJuridica.Nome,
                            Cnpj = pessoaJuridica.Cnpj,
                            InscricaoMunicipal = pessoaJuridica.InscricaoMunicipal,
                            InscricaoEstadual = pessoaJuridica.InscricaoEstadual,
                            Email = pessoaJuridica.Email,
                            Telefone = pessoaJuridica.Telefone
                        } : null,                       

                        Endereco = pessoaJuridica != null && pessoaJuridica.Endereco != null ? new EnderecoResponseDto
                        {
                            Logradouro = pessoaJuridica.Endereco.Logradouro,
                            Numero = pessoaJuridica.Endereco.Numero,
                            Bairro = pessoaJuridica.Endereco.Bairro,
                            Localidade = pessoaJuridica.Endereco.Localidade,
                            Uf = pessoaJuridica.Endereco.Uf,
                            Cep = pessoaJuridica.Endereco.Cep
                        } : null,
                    };

                    return dto;
                }).ToList();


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

