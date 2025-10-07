using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;
using ProconApp.Domain.Models.Dtos.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class TriagemHistoricoDomainService : ITriagemHistoricoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public TriagemHistoricoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<List<TriagemHistoricoResponseDto>> ConsultarTriagemHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.TriagemHistoricoRepository.GetTriagemHistoricoComRelacionamentosAsync(id);

                var response = historicos.Select(h => {
                    var dto = new TriagemHistoricoResponseDto
                    {
                        IdHistoricoTriagem = h.IdHistoricoTriagem,
                        IdTriagem = h.IdTriagem,
                        IdPessoa = h.IdPessoa,
                        IdEmpresa = h.IdEmpresa,
                        IdUsuario = h.IdUsuario,
                        IdTipoTriagem=h.IdTipoTriagem,
                        IdControleTriagem=h.IdControleTriagem,
                        DataAtualizacao = h.DataAtualizacao,
                        Orientacao = h.Orientacao,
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
                            // Nome = h.Usuario.Nome // se tiver
                        } : null,

                        Reclamante = h.Reclamante is not null ? new PessoaFisicaResponseDto
                        {
                            IdPessoa = h.Reclamante.IdPessoa.Value,
                            Nome = h.Reclamante.Nome,
                            Cpf = h.Reclamante.Cpf
                        } : null,

                        Empresa = h.Empresa is not null ? new PessoaJuridicaResponseDto
                        {
                            IdPessoa = h.Empresa.IdPessoa.Value,
                            Nome = h.Empresa.Nome,
                            Cnpj = h.Empresa.Cnpj
                        } : null,
                        ControleTriagem = h.ControleTriagem is not null ? new ControleTriagemResponseDto
                        {
                           // IdControleTriagem = h.ControleTriagem.IdControleTriagem.Value,
                            Codigo = h.ControleTriagem.Codigo,
                            AnoBase = h.ControleTriagem.AnoBase
                        } : null,
                        TipoTriagem = h.TipoTriagem is not null ? new TipoTriagemResponseDto
                        {
                            IdTipoTriagem = h.TipoTriagem.IdTipoTriagem.Value,
                            NomeTipoTriagem = h.TipoTriagem.NomeTipoTriagem,
                            //AnoBase = h.ControleTriagem.AnoBase
                        } : null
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
