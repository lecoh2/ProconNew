using AutoMapper;
using FastReport.Export.PdfSimple;
using FastReport;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoFisico;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace ProconApp.Domain.Services
{
    public class AtendimentoDomainService : IAtendimentoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AtendimentoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AtendimentoUpdateRequestDto> AlterarAtendimento(Guid id, AtendimentoUpdateRequestDto request)
        {
            if (request == null)
                throw new ApplicationException("Requisição inválida.");

            if (!request.IdUsuario.HasValue)
                throw new ApplicationException("Id do usuário é obrigatório.");

            var atendimentoStatus = await _unitOfWork.AtendimentoStatusRepository.GetById(request.IdAtendimentoStatus.Value);
            if (atendimentoStatus == null)
                throw new ApplicationException("Status de atendimento informado não encontrado.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // --- 1 - Buscar atendimento e usuário ---
                var atendimento = await _unitOfWork.AtendimentoRepository.GetByIdControleAtendimento(id);
                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrado.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                // --- 2 - Obter dados antes para histórico ---
                var atendimentoAntes = await _unitOfWork.AtendimentoRepository.ObterRelatorioAtendimentoUpdate(id);
                if (atendimentoAntes == null)
                    throw new ApplicationException("Atendimento para histórico não encontrado.");

                var dadosAntes = new
                {
                    atendimentoAntes.Fato,
                    atendimentoAntes.DataCadastro,
                    atendimentoAntes.DataAtualizacao,
                    atendimentoAntes.Prazo,
                    ControleAtendimento = atendimentoAntes.ControleAtendimento != null ? new
                    {
                        atendimentoAntes.ControleAtendimento.Codigo,
                        atendimentoAntes.ControleAtendimento.AnoBase
                    } : null,
                    grupoReclamadasAtendimento = atendimentoAntes.GrupoReclamadasAtendimento?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesAtendimento = atendimentoAntes.GrupoReclamantesAtendimento?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoFisico = atendimentoAntes.GrupoRepresentanteAtendimentoFisico?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoJuridico = atendimentoAntes.GrupoRepresentanteAtendimentoJuridico?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoArtigos = atendimentoAntes.GrupoArtigosAtendimento?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    Usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    },
                    AtendimentoStatus = new
                    {
                        atendimentoStatus.IdAtendimentoStatus,
                        NomeStatusAtendimento = atendimentoStatus.NomeStatus
                    }
                };

                // --- 3 - Mapear campos do DTO para entidade ---
                _mapper.Map(request, atendimento);
                atendimento.IdUsuario = usuario.IdUsuario;
                atendimento.DataAtualizacao = DateTime.Now;

                // --- 4 - Atualizar prazo se for Dilação de Prazo ---
                if (atendimentoStatus.NomeStatus?.Trim() == "Dilação de Prazo" && request.Prazo.HasValue)
                {
                    int prazoDias = request.Prazo.Value;
                    DateTime data = DateTime.Today;
                    int adicionados = 0;
                    while (adicionados < prazoDias)
                    {
                        data = data.AddDays(1);
                        if (data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday)
                            adicionados++;
                    }
                    atendimento.Prazo = data;
                }

                if (!atendimento.IdAtendimento.HasValue)
                    throw new ApplicationException("Atendimento sem identificador válido.");

                // --- 5 - Obter dados depois para histórico ---
                var atendimentoDepois = await _unitOfWork.AtendimentoRepository.ObterRelatorioAtendimentoUpdate(id);
                if (atendimentoDepois == null)
                    throw new ApplicationException("Atendimento atualizado não encontrado.");

                var dadosDepois = new
                {
                    atendimentoDepois.Fato,
                    atendimentoDepois.DataCadastro,
                    atendimentoDepois.DataAtualizacao,
                    atendimentoDepois.Prazo,
                    ControleAtendimento = atendimentoDepois.ControleAtendimento != null ? new
                    {
                        atendimentoDepois.ControleAtendimento.Codigo,
                        atendimentoDepois.ControleAtendimento.AnoBase
                    } : null,
                    grupoReclamadasAtendimento = atendimentoDepois.GrupoReclamadasAtendimento?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesAtendimento = atendimentoDepois.GrupoReclamantesAtendimentoPJ?.Select(r => r.PessoaPJ?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoFisico = atendimentoDepois.GrupoRepresentanteAtendimentoFisico?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoJuridico = atendimentoDepois.GrupoRepresentanteAtendimentoJuridico?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoArtigos = atendimentoDepois.GrupoArtigosAtendimento?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    Usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    },
                    AtendimentoStatus = new
                    {
                        atendimentoStatus.IdAtendimentoStatus,
                        NomeStatusAtendimento = atendimentoStatus.NomeStatus
                    }
                };

                // --- 6 - Criar histórico ---
                var historico = new AtendimentoHistorico
                {
                    IdHistoricoAtendimento = Guid.NewGuid(),
                    IdAtendimento = atendimento.IdAtendimento.Value,
                    IdUsuario = request.IdUsuario.Value,
                    DataAlteracao = DateTime.Now,
                    TipoAlteracao = "Edição",
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                // --- 7 - Salvar alterações ---
                await _unitOfWork.AtendimentoRepository.UpdateAsync(atendimento);
                await _unitOfWork.AtendimentoHistoricoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                // --- 8 - Retornar DTO atualizado ---
                // --- 8 - Retornar DTO atualizado ---
                var (codigoNullable, anoBase) = await _unitOfWork.AtendimentoRepository.ObterCodigoEAnoBaseAsync(atendimento.IdAtendimento.Value);

                int codigo = codigoNullable ?? 0; // ou outro valor padrão
                request.Codigo = codigo;
                request.AnoBase = anoBase;

                return request;

            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento do atendimento para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao atualizar o Atendimento.", ex);
            }
        }
        public async Task<AtendimentoUpdateRequestDto> AlterarAtendimentoPJ(Guid id, AtendimentoUpdateRequestDto request)
        {
            if (request == null)
                throw new ApplicationException("Requisição inválida.");

            if (!request.IdUsuario.HasValue)
                throw new ApplicationException("Id do usuário é obrigatório.");

            var atendimentoStatus = await _unitOfWork.AtendimentoStatusRepository.GetById(request.IdAtendimentoStatus.Value);
            if (atendimentoStatus == null)
                throw new ApplicationException("Status de atendimento informado não encontrado.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // --- 1 - Buscar atendimento e usuário ---
                var atendimento = await _unitOfWork.AtendimentoRepository.GetByIdControleAtendimento(id);
                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrado.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                // --- 2 - Obter dados antes para histórico ---
                var atendimentoAntes = await _unitOfWork.AtendimentoRepository.ObterRelatorioAtendimentoUpdatePJ(id);
                if (atendimentoAntes == null)
                    throw new ApplicationException("Atendimento para histórico não encontrado.");

                var dadosAntes = new
                {
                    atendimentoAntes.Fato,
                    atendimentoAntes.DataCadastro,
                    atendimentoAntes.DataAtualizacao,
                    atendimentoAntes.Prazo,
                    ControleAtendimento = atendimentoAntes.ControleAtendimento != null ? new
                    {
                        atendimentoAntes.ControleAtendimento.Codigo,
                        atendimentoAntes.ControleAtendimento.AnoBase
                    } : null,
                    grupoReclamadasAtendimento = atendimentoAntes.GrupoReclamadasAtendimento?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesAtendimento = atendimentoAntes.GrupoReclamantesAtendimentoPJ?.Select(r => r.PessoaPJ?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoFisico = atendimentoAntes.GrupoRepresentanteAtendimentoFisico?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoJuridico = atendimentoAntes.GrupoRepresentanteAtendimentoJuridico?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoArtigos = atendimentoAntes.GrupoArtigosAtendimento?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    Usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    },
                    AtendimentoStatus = new
                    {
                        atendimentoStatus.IdAtendimentoStatus,
                        NomeStatusAtendimento = atendimentoStatus.NomeStatus
                    }
                };

                // --- 3 - Mapear campos do DTO para entidade ---
                // --- 3 - Mapear SOMENTE campos simples ---
                atendimento.Fato = request.Fato;
                atendimento.Protocolo = request.Protocolo;
                atendimento.IdAtendimentoStatus = request.IdAtendimentoStatus;
                atendimento.IdUsuario = usuario.IdUsuario;
                atendimento.DataAtualizacao = DateTime.Now;

                // NUNCA deixe o AutoMapper mexer em navegações aqui

                atendimento.IdUsuario = usuario.IdUsuario;
                atendimento.DataAtualizacao = DateTime.Now;

                // --- 4 - Atualizar prazo se for Dilação de Prazo ---
                if (atendimentoStatus.NomeStatus?.Trim() == "Dilação de Prazo" && request.Prazo.HasValue)
                {
                    int prazoDias = request.Prazo.Value;
                    DateTime data = DateTime.Today;
                    int adicionados = 0;
                    while (adicionados < prazoDias)
                    {
                        data = data.AddDays(1);
                        if (data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday)
                            adicionados++;
                    }
                    atendimento.Prazo = data;
                }

                if (!atendimento.IdAtendimento.HasValue)
                    throw new ApplicationException("Atendimento sem identificador válido.");

                // --- 5 - Obter dados depois para histórico ---
                var atendimentoDepois = await _unitOfWork.AtendimentoRepository.ObterRelatorioAtendimentoUpdatePJ(id);
                if (atendimentoDepois == null)
                    throw new ApplicationException("Atendimento atualizado não encontrado.");

                var dadosDepois = new
                {
                    atendimentoDepois.Fato,
                    atendimentoDepois.DataCadastro,
                    atendimentoDepois.DataAtualizacao,
                    atendimentoDepois.Prazo,
                    ControleAtendimento = atendimentoDepois.ControleAtendimento != null ? new
                    {
                        atendimentoDepois.ControleAtendimento.Codigo,
                        atendimentoDepois.ControleAtendimento.AnoBase
                    } : null,
                    grupoReclamadasAtendimento = atendimentoDepois.GrupoReclamadasAtendimento?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesAtendimento = atendimentoDepois.GrupoReclamantesAtendimentoPJ?.Select(r => r.PessoaPJ?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoFisico = atendimentoDepois.GrupoRepresentanteAtendimentoFisico?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoJuridico = atendimentoDepois.GrupoRepresentanteAtendimentoJuridico?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoArtigos = atendimentoDepois.GrupoArtigosAtendimento?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    Usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    },
                    AtendimentoStatus = new
                    {
                        atendimentoStatus.IdAtendimentoStatus,
                        NomeStatusAtendimento = atendimentoStatus.NomeStatus
                    }
                };

                // --- 6 - Criar histórico ---
                var historico = new AtendimentoHistorico
                {
                    IdHistoricoAtendimento = Guid.NewGuid(),
                    IdAtendimento = atendimento.IdAtendimento.Value,
                    IdUsuario = request.IdUsuario.Value,
                    DataAlteracao = DateTime.Now,
                    TipoAlteracao = "Edição",
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                // --- 7 - Salvar alterações ---
                await _unitOfWork.AtendimentoRepository.UpdateAsync(atendimento);
                await _unitOfWork.AtendimentoHistoricoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                // --- 8 - Retornar DTO atualizado ---
                // --- 8 - Retornar DTO atualizado ---
                var (codigoNullable, anoBase) = await _unitOfWork.AtendimentoRepository.ObterCodigoEAnoBaseAsync(atendimento.IdAtendimento.Value);

                int codigo = codigoNullable ?? 0; // ou outro valor padrão
                request.Codigo = codigo;
                request.AnoBase = anoBase;

                return request;

            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento do atendimento para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao atualizar o Atendimento.", ex);
            }
        }
        
        // Implementação com paginalçao
        //public async Task<PagedResult<AtendimentoResponseDto>> ConsultarAtendimentoComPaginacao(int pageNumber, int pageSize)
        //{
        //    try
        //    {
        //        var paged = await _unitOfWork.AtendimentoRepository.GetAtendimentoCompletoComPaginacaoAsync(pageNumber, pageSize);

        //        // se preferir lançar quando vazio (como antes), mantenha a lógica; eu recomendo retornar empty result
        //        if (paged == null || !paged.Items.Any())
        //            throw new InvalidOperationException("Nenhum atendimento encontrado.");

        //        return paged;
        //    }
        //    catch (InvalidOperationException)
        //    {
        //        // repassa a exceção específica (se você quiser tratar)
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        // leitura: não precisa rollback em consultas mas mantenho log/throw
        //        // await _unitOfWork.RollbackAsync(); // não é obrigatório para leitura
        //        throw new ApplicationException("Erro ao consultar atendimentos.", ex);
        //    }
        //}

        public async Task<PagedResult<AtendimentoResponseDto>> ConsultarAtendimentoComPaginacao(
int pageNumber,
int pageSize,
string? searchTerm = null)  // adiciona searchTerm
        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.AtendimentoRepository
                    .GetAtendimentoCompletoComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<AtendimentoResponseDto>
                    {
                        Items = new List<AtendimentoResponseDto>(),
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

        public async Task<PagedResult<AtendimentoResponseDto>> ConsultarAtendimentoPJComPaginacao(
int pageNumber,
int pageSize,
string? searchTerm = null)  // adiciona searchTerm
        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.AtendimentoRepository
                    .GetAtendimentoCompletoPJComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<AtendimentoResponseDto>
                    {
                        Items = new List<AtendimentoResponseDto>(),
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
        public async Task<List<AtendimentoResponseDto>> ConsultarAtendimento()
        {
            try
            {
                var atendimentos = await _unitOfWork.AtendimentoRepository.GetAtendimentoCompletaAsync();

                if (atendimentos == null || !atendimentos.Any())
                {
                    throw new InvalidOperationException("Nenhum Atendimento encontrado.");
                }

                return atendimentos;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }
        public async Task<List<AtendimentoResponseDto>> ConsultarAtendimentoPorPerido(DateTime dtInicial, DateTime dtFinal)
        {
            try
            {
                var audiencias = await _unitOfWork.AtendimentoRepository.GetAtendimentoPorPeriodosAsync(dtInicial, dtFinal);

                if (audiencias == null || !audiencias.Any())
                    throw new ApplicationException("Nenhuma antendimento encontrada no período informado.");

                return _mapper.Map<List<AtendimentoResponseDto>>(audiencias);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Erro ao consultar audiências por período.", ex);
            }
        }

        public async Task<AtendimentoResponseDto> ConsultarEditarAtendimento(int codigo, string anoBase)
        {
            try
            {
                var atendimento = await _unitOfWork.AtendimentoRepository.GetAtendimentoConsultaEditcaoAsync(codigo, anoBase);


                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrado.");

                // Mapeia a entidade Atendimento para o DTO correspondente
                return _mapper.Map<AtendimentoResponseDto>(atendimento);

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                // Aqui é recomendável registrar o erro ou encapsular a exceção com mais contexto se necessário
                throw new ApplicationException($"Erro ao consultar atendimento para edição: {ex.Message}", ex);
            }
        }

        public async Task<AtendimentoResponseDto> Criar(AtendimentoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1 Validar o usuario
                // Validação de Usuário
                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);

                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");


                //var resultado = await _unitOfWork.ResultadoRepository.GetById(request.IdResultado.Value);
                //if (resultado == null)
                //    throw new ApplicationException("Usuário informado não encontrado.");
                #endregion

                #region 2 Criar ControleReclamacao com código e ano

                var controle = _mapper.Map<ControleAtendimento>(request);
                //  controle.IdControleAtendimento = Guid.NewGuid(); // ADICIONAR ESTA LINHA
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleAtendimentoRepository.GetAnoAtualAsync(anoAtual);
                var ultimoCodigo = await _unitOfWork.ControleAtendimentoRepository.GetUltimoCodigolAsync(anoAtual);

                controle.AnoBase = anoAtual.ToString();
                controle.Codigo = (ano == 0) ? 1 : ultimoCodigo + 1;
                controle.DataCadastro = DateTime.Now;

                await _unitOfWork.ControleAtendimentoRepository.AddAsync(controle);
                #endregion
                if (!Guid.TryParse("2ed890d2-95ec-461c-80c1-8e50d70e1b1f", out var idStatus))
                {
                    throw new InvalidOperationException("O IdAtendimentoStatus informado é inválido.");
                }
                #region 3 Criar ATendimento vinculada ao controle
                var atendimento = _mapper.Map<Atendimento>(request);
                atendimento.IdAtendimento = Guid.NewGuid();
                atendimento.IdControleAtendimento = controle.IdControleAtendimento;
                atendimento.IdUsuario = usuario.IdUsuario;
                atendimento.DataCadastro = DateTime.Now;
                atendimento.IdAtendimentoStatus = idStatus;

                if (!string.IsNullOrWhiteSpace(atendimento.Fato))
                {
                    // Substitui tanto \r\n (Windows) quanto \n (Linux/Mac) por <br>
                    atendimento.Fato = atendimento.Fato
                        .Replace("\r\n", "<br>")
                        .Replace("\n", "<br>")
                        .Replace("\r", "<br>");
                }

                int prazoDias = request.Prazo.Value;
                var dataBase = DateTime.Today;
               
                int diasUteisParaAdicionar = 8;

                int adicionados = 0;
                DateTime dataFinal = dataBase;

                while (adicionados < diasUteisParaAdicionar)
                {
                    dataFinal = dataFinal.AddDays(1);

                    // Verifica se é dia útil (segunda a sexta)
                    if (dataFinal.DayOfWeek != DayOfWeek.Saturday && dataFinal.DayOfWeek != DayOfWeek.Sunday)
                    {
                        adicionados++;
                    }
                }
                atendimento.Prazo = dataFinal;

                await _unitOfWork.AtendimentoRepository.AddAsync(atendimento);
                #endregion

                #region 4  Adicionar Reclamantes
                foreach (var dto in request.GrupoReclamantesAtendimentoRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamante);
                    if (pessoa == null)
                        throw new ApplicationException($"Reclamante com ID {dto.IdReclamante} não encontrado.");

                    await _unitOfWork.GrupoReclamantesAtendimentoRepository.AddAsync(new GrupoReclamantesAtendimento
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamante = pessoa.IdPessoa.Value
                    });
                }
                #endregion
                foreach (var dto in request.GrupoRepresentantesAtendimentoFisicoRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamante);
                    if (pessoa == null)
                        throw new ApplicationException($"Reclamante com ID {dto.IdReclamante} não encontrado.");

                    await _unitOfWork.GrupoRepresenteAtendimetoFisicoRepository.AddAsync(new GrupoRepresentanteAtendimentoFisico
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamante = pessoa.IdPessoa.Value
                    });
                }

                #region 5 Adicionar Reclamadas
                foreach (var dto in request.GrupoReclamadasAtendimentoRequest)
                {
                    var empresa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamada);
                    if (empresa == null)
                        throw new ApplicationException($"Reclamada com ID {dto.IdReclamada} não encontrada.");

                    await _unitOfWork.GrupoReclamadasAtendimentoRepository.AddAsync(new GrupoReclamadasAtendimento
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamada = empresa.IdPessoa.Value
                    });
                }

                #endregion
                foreach (var dto in request.GrupoRepresentantesAtendimentoJuridicoRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamada);
                    if (pessoa == null)
                        throw new ApplicationException($"O representante com ID {dto.IdReclamada} não encontrado.");

                    await _unitOfWork.GrupoRepresentanteAtendimentoJuridicoRepository.AddAsync(new GrupoRepresentanteAtendimentoJuridico
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamada = pessoa.IdPessoa.Value
                    });
                }

                #region Cadastrar lista de argigos
                foreach (var dto in request.GrupoArtigoAtendimentoRequest)
                {
                    var artigo = await _unitOfWork.ArtigoRepository.GetByIdAsync(dto.idArtigo);
                    if (artigo == null)
                        throw new ApplicationException($"Artigo com ID {dto.idArtigo} não encontrado.");

                    await _unitOfWork.GrupoArtigoAtendimentoRepository.AddAsync(new GrupoArtigosAtendimento
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdArtigo = artigo.IdArtigo.Value
                    });
                }
                #endregion

                #region 6 Comitar e salvar os dados
                await _unitOfWork.CommitAsync();
                #endregion
                #region 7 Retornar os dados em tela
                var atendimentoCompleto = await _unitOfWork.AtendimentoRepository
                    .GetAtendimentoComGrupoReclamantesAsync(atendimento.IdAtendimento.Value);

                return _mapper.Map<AtendimentoResponseDto>(atendimentoCompleto);
                #endregion
            }
            #region 8 retonar possiveis erros
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento o atendimento para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar o atendimento.", ex);
            }
            #endregion
        }

        public async Task<AtendimentoResponseDto> CriarPJ(AtendimentoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1 Validar o usuario
                // Validação de Usuário
                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);

                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");


                //var resultado = await _unitOfWork.ResultadoRepository.GetById(request.IdResultado.Value);
                //if (resultado == null)
                //    throw new ApplicationException("Usuário informado não encontrado.");
                #endregion

                #region 2 Criar ControleReclamacao com código e ano

                var controle = _mapper.Map<ControleAtendimento>(request);
                //  controle.IdControleAtendimento = Guid.NewGuid(); // ADICIONAR ESTA LINHA
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleAtendimentoRepository.GetAnoAtualAsync(anoAtual);
                var ultimoCodigo = await _unitOfWork.ControleAtendimentoRepository.GetUltimoCodigolAsync(anoAtual);

                controle.AnoBase = anoAtual.ToString();
                controle.Codigo = (ano == 0) ? 1 : ultimoCodigo + 1;
                controle.DataCadastro = DateTime.Now;

                await _unitOfWork.ControleAtendimentoRepository.AddAsync(controle);
                #endregion
                if (!Guid.TryParse("2ed890d2-95ec-461c-80c1-8e50d70e1b1f", out var idStatus))
                {
                    throw new InvalidOperationException("O IdAtendimentoStatus informado é inválido.");
                }
                #region 3 Criar ATendimento vinculada ao controle
                var atendimento = _mapper.Map<Atendimento>(request);
                atendimento.IdAtendimento = Guid.NewGuid();
                atendimento.IdControleAtendimento = controle.IdControleAtendimento;
                atendimento.IdUsuario = usuario.IdUsuario;
                atendimento.DataCadastro = DateTime.Now;
                atendimento.IdAtendimentoStatus = idStatus;

                if (!string.IsNullOrWhiteSpace(atendimento.Fato))
                {
                    // Substitui tanto \r\n (Windows) quanto \n (Linux/Mac) por <br>
                    atendimento.Fato = atendimento.Fato
                        .Replace("\r\n", "<br>")
                        .Replace("\n", "<br>")
                        .Replace("\r", "<br>");
                }

                int prazoDias = request.Prazo.Value;
                var dataBase = DateTime.Today;

                int diasUteisParaAdicionar = 8;

                int adicionados = 0;
                DateTime dataFinal = dataBase;

                while (adicionados < diasUteisParaAdicionar)
                {
                    dataFinal = dataFinal.AddDays(1);

                    // Verifica se é dia útil (segunda a sexta)
                    if (dataFinal.DayOfWeek != DayOfWeek.Saturday && dataFinal.DayOfWeek != DayOfWeek.Sunday)
                    {
                        adicionados++;
                    }
                }
                atendimento.Prazo = dataFinal;

                await _unitOfWork.AtendimentoRepository.AddAsync(atendimento);
                #endregion

                #region 4  Adicionar Reclamantes
                foreach (var dto in request.GrupoReclamantesAtendimentoPJRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamante);
                    if (pessoa == null)
                        throw new ApplicationException($"Reclamante com ID {dto.IdReclamante} não encontrado.");

                    await _unitOfWork.GrupoReclamantesAtendimentoPJRepository.AddAsync(new GrupoReclamantesAtendimentoPJ
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamante = pessoa.IdPessoa.Value
                    });
                }
                #endregion
                foreach (var dto in request.GrupoRepresentantesAtendimentoFisicoRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamante);
                    if (pessoa == null)
                        throw new ApplicationException($"Reclamante com ID {dto.IdReclamante} não encontrado.");

                    await _unitOfWork.GrupoRepresenteAtendimetoFisicoRepository.AddAsync(new GrupoRepresentanteAtendimentoFisico
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamante = pessoa.IdPessoa.Value
                    });
                }

                #region 5 Adicionar Reclamadas
                foreach (var dto in request.GrupoReclamadasAtendimentoRequest)
                {
                    var empresa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamada);
                    if (empresa == null)
                        throw new ApplicationException($"Reclamada com ID {dto.IdReclamada} não encontrada.");

                    await _unitOfWork.GrupoReclamadasAtendimentoRepository.AddAsync(new GrupoReclamadasAtendimento
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamada = empresa.IdPessoa.Value
                    });
                }

                #endregion
                foreach (var dto in request.GrupoRepresentantesAtendimentoJuridicoRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamada);
                    if (pessoa == null)
                        throw new ApplicationException($"O representante com ID {dto.IdReclamada} não encontrado.");

                    await _unitOfWork.GrupoRepresentanteAtendimentoJuridicoRepository.AddAsync(new GrupoRepresentanteAtendimentoJuridico
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdReclamada = pessoa.IdPessoa.Value
                    });
                }

                #region Cadastrar lista de argigos
                foreach (var dto in request.GrupoArtigoAtendimentoRequest)
                {
                    var artigo = await _unitOfWork.ArtigoRepository.GetByIdAsync(dto.idArtigo);
                    if (artigo == null)
                        throw new ApplicationException($"Artigo com ID {dto.idArtigo} não encontrado.");

                    await _unitOfWork.GrupoArtigoAtendimentoRepository.AddAsync(new GrupoArtigosAtendimento
                    {
                        IdAtendimento = atendimento.IdAtendimento.Value,
                        IdArtigo = artigo.IdArtigo.Value
                    });
                }
                #endregion

                #region 6 Comitar e salvar os dados
                await _unitOfWork.CommitAsync();
                #endregion
                #region 7 Retornar os dados em tela
                var atendimentoCompleto = await _unitOfWork.AtendimentoRepository
                    .GetAtendimentoComGrupoReclamantesAsync(atendimento.IdAtendimento.Value);

                return _mapper.Map<AtendimentoResponseDto>(atendimentoCompleto);
                #endregion
            }
            #region 8 retonar possiveis erros
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento o atendimento para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar o atendimento.", ex);
            }
            #endregion
        }

        public async Task<MemoryStream> ObterRelatorioAtendimento(int codigo, string anoBase)
        {
            var atendimentoDto = await _unitOfWork.AtendimentoRepository.ObterRelatorioAtendimento(codigo, anoBase);

            if (atendimentoDto == null)
                throw new Exception("Atendimento não encontrada");

            // Limpa o HTML gerado pelo Quill Editor
            atendimentoDto.Fato = atendimentoDto.Fato?.Replace("\r\n", "<br>").Replace("\n", "<br>");

            var report = new Report();
            report.Load("Reports/Atendimento.frx");

            report.RegisterData(new [] { atendimentoDto }, "Atendimento");
            report.GetDataSource("Atendimento").Enabled = true;

            report.SetParameterValue("Codigo", codigo);
            report.SetParameterValue("AnoBase", anoBase);

            report.Prepare();

            var memoryStream = new MemoryStream();
            var pdfExport = new PDFSimpleExport();
            report.Export(pdfExport, memoryStream);

            memoryStream.Position = 0;
            report.Dispose();

            return memoryStream;
        }
        public async Task<MemoryStream> ObterRelatorioAtendimentoPJ(int codigo, string anoBase)
        {
            var atendimentoDto = await _unitOfWork.AtendimentoRepository.ObterRelatorioAtendimentoPJ(codigo, anoBase);

            if (atendimentoDto == null)
                throw new Exception("Atendimento não encontrada");

            // Limpa o HTML gerado pelo Quill Editor
            atendimentoDto.Fato = atendimentoDto.Fato?.Replace("\r\n", "<br>").Replace("\n", "<br>");

            var report = new Report();
            report.Load("Reports/AtendimentoPJ.frx");

            report.RegisterData(new[] { atendimentoDto }, "Atendimento");
            report.GetDataSource("Atendimento").Enabled = true;

            report.SetParameterValue("Codigo", codigo);
            report.SetParameterValue("AnoBase", anoBase);

            report.Prepare();

            var memoryStream = new MemoryStream();
            var pdfExport = new PDFSimpleExport();
            report.Export(pdfExport, memoryStream);

            memoryStream.Position = 0;
            report.Dispose();

            return memoryStream;
        }
        public static string ConverterHtmlParaFastReport(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            return html
                // Parágrafos => quebra dupla de linha
                .Replace("<p>", "")
                .Replace("</p>", "<br><br>")

                // Quebra de linha
                .Replace("<br>", "<br>")
                .Replace("<br/>", "<br>")
                .Replace("<br />", "<br>")

                // Negrito
                .Replace("<strong>", "<b>")
                .Replace("</strong>", "</b>")
                .Replace("<b>", "<b>")
                .Replace("</b>", "</b>")

                // Itálico
                .Replace("<em>", "<i>")
                .Replace("</em>", "</i>")
                .Replace("<i>", "<i>")
                .Replace("</i>", "</i>")

                // Sublinhado
                .Replace("<u>", "<u>")
                .Replace("</u>", "</u>")

                // Listas não ordenadas
                .Replace("<ul>", "")
                .Replace("</ul>", "")
                .Replace("<li>", "• ")
                .Replace("</li>", "<br>")

                // Espaços especiais
                .Replace("&nbsp;", " ")

                // Remoção de qualquer nova linha extra
                .Replace("\n", "")
                .Replace("\r", "");
        }

        public async Task<List<AtendimentoResponseDto>> ConsultarAtendimentoPorId(Guid id)
        {
            try
            {
                var atendimentos = await _unitOfWork.AtendimentoRepository.GetAtendimentoCompletaByIdAsync(id);

                if (atendimentos == null || !atendimentos.Any())
                {
                    throw new InvalidOperationException("Nenhum atendimento encontrado.");
                }

                return atendimentos;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar atendimento.", ex);
            }
        }
        public async Task<List<AtendimentoResponseDto>> ConsultarAtendimentoPjPorId(Guid id)
        {
            try
            {
                var atendimentos = await _unitOfWork.AtendimentoRepository.GetAtendimentoCompletoPJByIdAsync(id);

                if (atendimentos == null || !atendimentos.Any())
                {
                    throw new InvalidOperationException("Nenhum atendimento encontrado.");
                }

                return atendimentos;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar atendimento.", ex);
            }
        }

        public async Task<AtendimentoResponseDto> ConsultarReclamacaAtendimento(int codigo, string anoBase)
        {
            try
            {


                var atendimento = await _unitOfWork.AtendimentoRepository.ConsultarReclamacaAtendimento(codigo, anoBase);

                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrada.");


                var atendimentoExite = await _unitOfWork.ReclamacaoRepository.AtendimentoExist(atendimento.IdAtendimento.Value);
                if (atendimentoExite != null)
                    throw new ApplicationException("Este atendimento já está vinculado a uma reclamação.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                // return _mapper.Map<ReclamacaoResponseDto>(reclamacao);


                return _mapper.Map<AtendimentoResponseDto>(atendimento);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<AtendimentoResponseDto> ConsultarGrupoAtendimentoReclamacao(Guid idAtendimento)
        {
            try
            {


                var atendimento = await _unitOfWork.AtendimentoRepository.GetGrupoAtendimentoReclamacao(idAtendimento);

                if (atendimento == null)
                    throw new ApplicationException("Atendimento não encontrada.");


              

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                // return _mapper.Map<ReclamacaoResponseDto>(reclamacao);


                return _mapper.Map<AtendimentoResponseDto>(atendimento);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<QuantidadeAtendimentosDto> ConsultarQuantidadeAtendimentos(string? anoBase = null)
        {
            // Aqui você chama o repositório
            return await _unitOfWork.AtendimentoRepository.GetQuantidadeAtendimentosAsync(anoBase);
            
        }
        public async Task<List<GraficoAtendimentoDto>> ConsultarGraficAtendimento()
        {
            var dados = await _unitOfWork.AtendimentoRepository.GetGraficoAtendimentoAsync();

            // Lista de todos os meses
            var meses = Enumerable.Range(1, 12);

            // Lista de tipos existentes
            var tipos = dados.Select(d => d.Tipo).Distinct();

            var resultado = new List<GraficoAtendimentoDto>();

            foreach (var tipo in tipos)
            {
                foreach (var mes in meses)
                {
                    var item = dados.FirstOrDefault(d => d.Mes == mes && d.Tipo == tipo);
                    resultado.Add(new GraficoAtendimentoDto
                    {
                        Mes = mes,
                        Tipo = tipo.ToString(), // converte int para string
                        Quantidade = item?.Quantidade ?? 0
                    });
                }
            }

            return resultado;
        }
        public async Task<List<AtendimentoResponseDto>> Consultar5UltimosAtendimento()
        {
            try
            {
                var atendimentos = await _unitOfWork.AtendimentoRepository.GetUltimas5AtendimentosAsync();

                if (atendimentos == null || !atendimentos.Any())
                    throw new ApplicationException("Nenhuma Atendimento encontrado.");

                return atendimentos;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar atendiemntos.", ex);
            }
        }

    }
}
