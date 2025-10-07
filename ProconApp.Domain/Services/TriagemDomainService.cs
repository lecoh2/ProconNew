using AutoMapper;
using FastReport;
using FastReport.Data;
using FastReport.Export.PdfSimple;
using FastReport.Utils;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class TriagemDomainService : ITriagemDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public TriagemDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<TriagemResponseDto> Criar(TriagemRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var pessoaExistente = await _unitOfWork.PessoaRepository.GetById(request.IdPessoa);
                if (pessoaExistente == null)
                    throw new ApplicationException("Pessoa informada não encontrada.");
                var empresaExistente = await _unitOfWork.PessoaRepository.GetById(request.IdEmpresa.Value);
                if (empresaExistente == null)
                    throw new ApplicationException("Empresa informada não encontrada.");
                var usuarioExistente = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuarioExistente == null)
                    throw new ApplicationException("Usuário informado não encontrado.");
                var tipoTriagem = await _unitOfWork.TipoTriagemRepository.GetByIdAsync(request.IdTipoTriagem.Value);
                if (tipoTriagem == null)
                    throw new ApplicationException("Tipo de triagem informado não encontrado.");
                var controleTriagem = _mapper.Map<ControleTriagem>(request);
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleTriagemRepository.GetAnoAtualAsync(anoAtual);
                var codigo = await _unitOfWork.ControleTriagemRepository.GetUltimoCodigolAsync(anoAtual);
                if (ano == 0)
                {
                    controleTriagem = new ControleTriagem
                    {
                        AnoBase = anoAtual.ToString(),
                        Codigo = 1
                    };
                }
                else
                {
                    controleTriagem = new ControleTriagem
                    {
                        AnoBase = anoAtual.ToString(),
                        Codigo = codigo + 1

                    };
                }
                controleTriagem.DataCadastro = DateTime.Now;


                await _unitOfWork.ControleTriagemRepository.AddAsync(controleTriagem);

                var triagem = _mapper.Map<Triagem>(request);
                triagem.IdTriagem = Guid.NewGuid();
                triagem.DataChegada = DateTime.Now;
                triagem.IdControleTriagem = controleTriagem.IdControleTriagem;
                triagem.IdPessoa = pessoaExistente.IdPessoa;
                triagem.IdEmpresa = empresaExistente.IdPessoa;
                triagem.IdUsuario = usuarioExistente.IdUsuario;
                triagem.IdTipoTriagem = tipoTriagem.IdTipoTriagem;
                await _unitOfWork.TriagemRepository.AddAsync(triagem);

                await _unitOfWork.CommitAsync();

                //  Agora, buscar de novo a triagem já com os relacionamentos carregados
                var triagemCompleta = await _unitOfWork.TriagemRepository.GetTriagemComRelacionamentosIdAsync(triagem.IdTriagem.Value);

                //  Agora sim fazer o mapeamento
                var response = _mapper.Map<TriagemResponseDto>(triagemCompleta);

                return response;
            }

            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento de Triagem para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar a triagem.", ex);
            }

        }

        public async Task<List<TriagemResponseDto>> ConsultarTriagem()
        {

            try
            {
                var triagem = await _unitOfWork.TriagemRepository.GetTriagemComRelacionamentosAsync(); // usa o novo método
                var response = _mapper.Map<List<TriagemResponseDto>>(triagem);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<TriagemUpdateRequestDto> AlterarTriagem(Guid id, TriagemUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var triagem = await _unitOfWork.TriagemRepository.GetByIdAsync(id);
                if (triagem == null)
                    throw new ApplicationException("Triagem não encontrada para edição.");

                // Buscar dados antes com relacionamentos carregados
                var triagemAntes = await _unitOfWork.TriagemRepository.GetTriagemComControleAsync(id);

                // Montar objeto com dados detalhados para DadosAntes
                var dadosAntes = new
                {
                    triagemAntes.Orientacao,
                    ControleTriagem = triagemAntes.ControleTriagem != null ? new
                    {
                        triagemAntes.ControleTriagem.Codigo,
                        triagemAntes.ControleTriagem.AnoBase
                    } : null,
                    Pessoa = triagemAntes.Reclamante != null ? new
                    {
                        triagemAntes.Reclamante.Nome,
                        triagemAntes.Reclamante.Cpf
                    } : null,
                    Empresa = triagemAntes.Empresa != null ? new
                    {
                        triagemAntes.Empresa.Nome,
                        triagemAntes.Empresa.Cnpj
                    } : null,
                    Usuario = triagemAntes.Usuario != null ? new
                    {
                        triagemAntes.Usuario.IdUsuario,
                        triagemAntes.Usuario.Login,
                        triagemAntes.Usuario.Pessoa.Nome,
                       // triagemAntes.Usuario.Nome
                    } : null,
                    TipoTriagem = triagemAntes.TipoTriagem != null ? new
                    {
                        triagemAntes.TipoTriagem.NomeTipoTriagem
                    } : null,
                    triagemAntes.DataAtualizacao
                };

                // Aplicar alterações na triagem
                _mapper.Map(request, triagem);
                triagem.DataAtualizacao = DateTime.Now;

                await _unitOfWork.TriagemRepository.UpdateAsync(triagem);

                // Buscar dados depois com relacionamentos para montar DadosDepois
                var triagemDepois = await _unitOfWork.TriagemRepository.GetTriagemComControleAsync(id);

                var dadosDepois = new
                {
                    triagemDepois.Orientacao,
                    ControleTriagem = triagemDepois.ControleTriagem != null ? new
                    {
                        triagemDepois.ControleTriagem.Codigo,
                        triagemDepois.ControleTriagem.AnoBase
                    } : null,
                    Pessoa = triagemDepois.Reclamante != null ? new
                    {
                        triagemDepois.Reclamante.Nome,
                        triagemDepois.Reclamante.Cpf
                    } : null,
                    Empresa = triagemDepois.Empresa != null ? new
                    {
                        triagemDepois.Empresa.Nome,
                        triagemDepois.Empresa.Cnpj
                    } : null,
                    Usuario = triagemDepois.Usuario != null ? new
                    {
                        triagemDepois.Usuario.IdUsuario,
                        triagemDepois.Usuario.Login,
                        triagemDepois.Usuario.Pessoa.Nome,
                    } : null,
                    TipoTriagem = triagemDepois.TipoTriagem != null ? new
                    {
                        triagemDepois.TipoTriagem.NomeTipoTriagem
                    } : null,
                    triagemDepois.DataAtualizacao
                };

                // Criar histórico
                var historico = new TriagemHistorico
                {
                    IdHistoricoTriagem = Guid.NewGuid(),
                    IdTriagem = triagem.IdTriagem!.Value,
                    IdUsuario = request.IdUsuario!.Value,
                    IdPessoa = triagem.IdPessoa!.Value,
                    IdEmpresa = triagem.IdEmpresa!.Value,
                    IdTipoTriagem=triagem.IdTipoTriagem!.Value,
                    IdControleTriagem=triagem.IdControleTriagem!.Value,
                    Orientacao = triagem.Orientacao,
                    DataAtualizacao = DateTime.Now,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois),
                    Observacoes = request.Observacoes
                };

                await _unitOfWork.TriagemHistoricoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                var response = _mapper.Map<TriagemUpdateRequestDto>(triagemDepois);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        public async Task<MemoryStream> ObterRelatorioTriagem(int codigo, string anoBase)
        {
            var triagem = await _unitOfWork.ControleTriagemRepository.ObterRelatorioTriagem(codigo, anoBase);

            if (triagem == null)
                throw new Exception("Triagem não encontrada");

            var report = new Report(); // Sem "using" aqui
            report.Load("Reports/Triagem.frx");

            report.SetParameterValue("Codigo", codigo);
            report.SetParameterValue("AnoBase", anoBase);

            report.Prepare();

            var memoryStream = new MemoryStream();
            var pdfExport = new PDFSimpleExport();
            report.Export(pdfExport, memoryStream);

            memoryStream.Position = 0;

            report.Dispose(); // Aí sim faz o Dispose manualmente aqui depois da exportação.

            return memoryStream;
        }
        public async Task<TriagemResponseDto> ConsultarPorId(Guid idTriagem)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var triagem = await _unitOfWork.TriagemRepository.GetTriagemComRelacionamentosIdAsync(idTriagem);
                if (triagem == null)
                    throw new ApplicationException("Triagem não encontrada. Verifique o ID informado.");
                var response = _mapper.Map<TriagemResponseDto>(triagem);
                return response;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        //public async Task<TriagemUpdateRequestDto> AlterarTriagem(Guid id, TriagemUpdateRequestDto request)
        //{
        //    await _unitOfWork.BeginTransactionAsync();
        //    try
        //    {
        //        // Recuperar a pessoa
        //        var triagem = await _unitOfWork.TriagemRepository.GetByIdAsync(id);
        //        if (triagem == null)
        //            throw new ApplicationException("Triagem não encontrada para edição.");
        //        triagem.DataAtualizacao = DateTime.Now;
        //        _mapper.Map(request, triagem);
        //        // Atualizar pessoa
        //        await _unitOfWork.TriagemRepository.UpdateAsync(triagem);
        //        await _unitOfWork.CommitAsync();


        //        var response = _mapper.Map<TriagemUpdateRequestDto>(triagem);
        //        return response;
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackAsync();
        //        throw;
        //    }
        //}

       
    }
}
