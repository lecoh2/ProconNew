using AutoMapper;
using FastReport;
using FastReport.Export.PdfSimple;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class AudienciaDomainService : IAudienciaDomainService
    {
        //private readonly INivelRepository _nivelRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AudienciaDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AudienciaResponseDto> ConsultarEditarAudiencia(Guid id)
        {
            try
            {
                var audiencia = await _unitOfWork.AtaAudienciaRepository.GetAudienciaConsultaEditcaoAsync(id);

                if (audiencia == null)
                    throw new ApplicationException("Audiencia não encontrada.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                // return _mapper.Map<ReclamacaoResponseDto>(reclamacao);


                return _mapper.Map<AudienciaResponseDto>(audiencia);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<AudienciaResponseDto> ConsultarEditarAudienciaCodigoAno(int codigo, string anoBase)
        {
            try
            {
                var audiencia = await _unitOfWork.AtaAudienciaRepository.GetAudienciaConsultaEditcaoCodigoAnoAsync(codigo, anoBase);

                if (audiencia == null)
                    throw new ApplicationException("Audiencia não encontrada.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                // return _mapper.Map<ReclamacaoResponseDto>(reclamacao);


                return _mapper.Map<AudienciaResponseDto>(audiencia);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<AudienciaResponseDto> Criar(AudienciaRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Validação de Usuário

                var reclamacao = await _unitOfWork.AtaAudienciaRepository.GetById(request.IdReclamacao.Value);
                if (reclamacao != null)
                    throw new ApplicationException("Esta reclamação já está vinculada a uma audiência. Consulte ou edite, se necessário.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                var acordo = await _unitOfWork.AcordosRepository.GetById(request.IdAcordo.Value);
                if (acordo == null)
                    throw new ApplicationException("Acordo informado não encontrado.");

                // Criar ControleReclamacao com código e ano
                var controle = _mapper.Map<ControleAta>(request);
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleAtaRepository.GetAnoAtualAsync(anoAtual);
                var ultimoCodigo = await _unitOfWork.ControleAtaRepository.GetUltimoCodigolAsync(anoAtual);

                controle.AnoBase = anoAtual.ToString();
                controle.Codigo = (ano == 0) ? 1 : ultimoCodigo + 1;
                controle.DataCadastro = DateTime.Now;

                await _unitOfWork.ControleAtaRepository.AddAsync(controle);

                // Criar Reclamacao vinculada ao controle
                var audiencia = _mapper.Map<AtaAudiencia>(request);
                audiencia.IdAta = Guid.NewGuid();
                audiencia.IdControleAta = controle.IdControleAta;
                audiencia.IdAcordo = acordo.IdAcordo;
                audiencia.IdUsuario = usuario.IdUsuario;
                audiencia.DataCadastro = DateTime.Now;
                if (!string.IsNullOrWhiteSpace(audiencia.Fato))
                {
                    // Substitui tanto \r\n (Windows) quanto \n (Linux/Mac) por <br>
                    audiencia.Fato = audiencia.Fato
                        .Replace("\r\n", "<br>")
                        .Replace("\n", "<br>")
                        .Replace("\r", "<br>");
                }

                if (acordo.NomeAcordo == "Nova Audiência")
                {
                    audiencia.DataFinal = request.DataFinal;
                    audiencia.Hora = request.Hora;
                }

                // Cálculo automático de DataFinal considerando dias úteis ou corridos
                if (acordo.NomeAcordo == "Acordo Realizado" && request.Prazo.HasValue)
                {
                    int prazoDias = request.Prazo.Value;
                    bool usarDiasUteis = (request.Dias == 1);

                    var dataBase = DateTime.Today;

                    if (usarDiasUteis)
                    {
                        int adicionados = 0;
                        DateTime data = dataBase;
                        while (adicionados < prazoDias)
                        {
                            data = data.AddDays(1);
                            if (data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday)
                                adicionados++;
                        }
                        audiencia.Prazo = data;
                    }
                    else
                    {
                        audiencia.Prazo = dataBase.AddDays(prazoDias);
                        audiencia.Dias = 0;
                    }
                }


                await _unitOfWork.AtaAudienciaRepository.AddAsync(audiencia);

                // Adicionar Representantes (opcional)

                await _unitOfWork.CommitAsync();

                var audienciaCompleta = await _unitOfWork.AtaAudienciaRepository
                    .GetAudienciComGrupoAsync(audiencia.IdAta.Value);

                return _mapper.Map<AudienciaResponseDto>(audienciaCompleta);
            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                if (ex is ApplicationException)
                    throw;

                throw new ApplicationException("Erro ao criar a Audiência.", ex);
            }
        }
        public async Task<AudienciaUpdateResponseDto> AlterarAudiencia(Guid id, AudienciaUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                #region 1 Validação de Usuário
                var audienciaRequest = await _unitOfWork.AtaAudienciaRepository.GetByIdControleAudiencia(id);
                if (audienciaRequest == null)
                    throw new ApplicationException("Audiência não encontrada.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");
                #endregion

                var acordo = await _unitOfWork.AcordosRepository.GetById(request.IdAcordo.Value);
                if (acordo == null)
                    throw new ApplicationException("Acordo informado não encontrado.");
                #region 2 Buscar dados atuais para histórico (antes da atualização)
                var audienciaAntes = await _unitOfWork.AtaAudienciaRepository.GetRelatorioAudienciaUpdate(id);
                if (audienciaAntes == null)
                    throw new ApplicationException("Audiência para histórico não encontrada.");

                var dadosAntes = new
                {
                    audienciaAntes.Fato,
                    audienciaAntes.DataAtualizacao,
                    audienciaAntes.Prazo,
                    audienciaAntes.Dias,
                    audienciaAntes.DataFinal,
                    Hora = audienciaAntes.Hora.HasValue ? audienciaAntes.Hora.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture) : null,
                    ControleAta = audienciaAntes.ControleAta != null ? new
                    {
                        audienciaAntes.ControleAta.Codigo,
                        audienciaAntes.ControleAta.AnoBase
                    } : null,
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null,
                    Acordos = audienciaAntes.Acordos != null ? new
                    {
                        NomeAcordo = audienciaAntes.Acordos.NomeAcordo
                    } : null
                };
                #endregion

                #region 3 Atualizar audiência
                var idAcordoAntigo = audienciaRequest.IdAcordo;

                _mapper.Map(request, audienciaRequest);
                audienciaRequest.IdUsuario = usuario.IdUsuario;
                audienciaRequest.IdAcordo = acordo.IdAcordo;
                audienciaRequest.DataAtualizacao = DateTime.Now;
                if (request.IdAcordo != audienciaRequest.IdAcordo)
                {
                    audienciaRequest.Prazo = null;
                    audienciaRequest.Dias = null;
                    audienciaRequest.DataFinal = null;
                    audienciaRequest.Hora = null;
                }
                if (acordo.NomeAcordo == "Nova Audiência")
                {
                    audienciaRequest.DataFinal = request.DataFinal;
                    audienciaRequest.Hora = request.Hora;
                    audienciaRequest.Prazo = null;  // Limpar prazo
                    audienciaRequest.Dias = null;
                }

                // Cálculo automático de DataFinal considerando dias úteis ou corridos
                if (acordo.NomeAcordo == "Acordo Realizado" && request.Prazo.HasValue)
                {
                    int prazoDias = request.Prazo.Value;
                    bool usarDiasUteis = (request.Dias == 1);

                    var dataBase = DateTime.Today;

                    if (usarDiasUteis)
                    {
                        int adicionados = 0;
                        DateTime data = dataBase;
                        while (adicionados < prazoDias)
                        {
                            data = data.AddDays(1);
                            if (data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday)
                                adicionados++;
                        }
                        audienciaRequest.Prazo = data;
                    }
                    else
                    {
                        audienciaRequest.Prazo = dataBase.AddDays(prazoDias);
                        audienciaRequest.Dias = 0;
                    }
                }

                await _unitOfWork.AtaAudienciaRepository.UpdateAsync(audienciaRequest);
                #endregion

                #region 4 Buscar dados atualizados para histórico (depois da atualização)
                var audienciaDepois = await _unitOfWork.AtaAudienciaRepository.GetRelatorioAudienciaUpdate(id);
                Console.WriteLine("Acordo depois da atualização: " + audienciaDepois.Acordos?.NomeAcordo);
                if (audienciaDepois == null)
                    throw new ApplicationException("Audiência atualizada não encontrada.");

                var dadosDepois = new
                {
                    audienciaDepois.Fato,
                    audienciaDepois.DataAtualizacao,
                    audienciaDepois.Prazo,
                    audienciaDepois.Dias,
                    audienciaDepois.DataFinal,
                    Hora = audienciaDepois.Hora.HasValue ? audienciaDepois.Hora.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture) : null,
                    ControleAta = audienciaDepois.ControleAta != null ? new
                    {
                        audienciaDepois.ControleAta.Codigo,
                        audienciaDepois.ControleAta.AnoBase
                    } : null,
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null,
                    Acordos = audienciaDepois.Acordos != null ? new
                    {
                        NomeAcordo = audienciaDepois.Acordos.NomeAcordo  // aqui o nome do acordo atualizado!
                    } : null
                };

                #endregion

                #region 5 Criar histórico da alteração
                var historico = new AtaAudienciaHistorico
                {
                    IdHistoricoAta = Guid.NewGuid(),
                    IdAcordo = audienciaRequest.IdAcordo.Value,
                    IdAta = audienciaRequest.IdAta.Value,
                    IdUsuario = request.IdUsuario.Value,
                    DataAlteracao = DateTime.Now,
                    TipoAlteracao = "Edição",
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                await _unitOfWork.HistoricoAtaAudienciaRepository.AddAsync(historico);
                #endregion

                #region 6 Commit da transação
                await _unitOfWork.CommitAsync();
                #endregion

                #region 7 Retorna os dados atualizados

                return _mapper.Map<AudienciaUpdateResponseDto>(audienciaDepois);
                #endregion
            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                Console.WriteLine("Erro de mapeamento AutoMapper:");
                Console.WriteLine(ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("Detalhes internos:");
                Console.WriteLine(ex.InnerException.Message);

                throw new ApplicationException("Erro no mapeamento de audiência para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                // Log no console para diagnosticar localmente
                Console.WriteLine("Erro ao atualizar audiência: " + ex.Message);
                Console.WriteLine("StackTrace: " + ex.StackTrace);
                if (ex.InnerException != null)
                    Console.WriteLine("InnerException: " + ex.InnerException.Message);

                // Re-throw para o controller capturar a mensagem original
                throw;
            }
        }
        public async Task<List<AudienciaResponseDto>> ConsultarAudienciasPorPerido(DateTime dtInicial, DateTime dtFinal)
        {
            try
            {
                var audiencias = await _unitOfWork.AtaAudienciaRepository.GetConsultaAudienciaPorPeriodosAsync(dtInicial, dtFinal);

                if (audiencias == null || !audiencias.Any())
                    throw new ApplicationException("Nenhuma audiência encontrada no período informado.");

                return _mapper.Map<List<AudienciaResponseDto>>(audiencias);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Erro ao consultar audiências por período.", ex);
            }
        }
        public async Task<ReclamacaoResponseDto> ConsultarReclamacaAudiencia(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _unitOfWork.AtaAudienciaRepository.GetReclamacaoAudiencia(codigo, anoBase);

                if (reclamacao == null)
                    throw new ApplicationException("Reclamacao não encontrada.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                // return _mapper.Map<ReclamacaoResponseDto>(reclamacao);


                return _mapper.Map<ReclamacaoResponseDto>(reclamacao);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<AudienciaResponseDto>> ConsultarAudiencia()
        {
            try
            {
                var audiencias = await _unitOfWork.AtaAudienciaRepository.GetAudienciaConsultaAsync();

                if (audiencias == null || !audiencias.Any())
                    throw new ApplicationException("Nenhuma audiência encontrada.");

                return audiencias;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }

        public async Task<MemoryStream> ObterRelatorioAudiencia(int codigo, string anoBase)
        {
            var audienciaDto = await _unitOfWork.AtaAudienciaRepository.ObterRelatorioAudiencia(codigo, anoBase);

            if (audienciaDto == null)
                throw new Exception("Audiência não encontrada");

            // Limpa o HTML
            //audienciaDto.Fato = FunctionsHelper.ConverterHtmlParaFastReport(
            //    FunctionsHelper.LimparHtmlQuill(audienciaDto.Fato)
            //);
            audienciaDto.Fato = audienciaDto.Fato?.Replace("\r\n", "<br>").Replace("\n", "<br>");


            var report = new Report();
            report.Load("Reports/Audiencia.frx");

            // Aqui passamos o DTO como lista, igual ao atendimento
            report.RegisterData(new [] { audienciaDto }, "Audiencia");
            report.GetDataSource("Audiencia").Enabled = true;

            report.SetParameterValue("Codigo", codigo);
            report.SetParameterValue("AnoBase", anoBase);

            // Parâmetro opcional de data/hora
            //var dataHoraPorExtenso = DateTime.Now.ToString(
            //    "dddd, dd 'de' MMMM 'de' yyyy 'às' HH:mm'h'",
            //    new CultureInfo("pt-BR")
            //);
            //report.SetParameterValue("DataHoraExtenso", dataHoraPorExtenso);

            report.Prepare();

            var memoryStream = new MemoryStream();
            var pdfExport = new PDFSimpleExport();
            report.Export(pdfExport, memoryStream);

            memoryStream.Position = 0;
            report.Dispose();

            return memoryStream;
        }

        public async Task<QuantidadeAudienciaDto> ConsultarQuantidadeAudiencia(string? anoBase = null)
        {
            // Aqui você chama o repositório
            return await _unitOfWork.AtaAudienciaRepository.GetQuantidadeAudienciasAsync(anoBase);

        }
        public async Task<List<AudienciaResponseDto>> Consultar5UltimasAudiencia()
        {
            try
            {
                var audiencias = await _unitOfWork.AtaAudienciaRepository.GetUltimas5AudienciasAsync();

                if (audiencias == null || !audiencias.Any())
                    throw new ApplicationException("Nenhuma audiência encontrada.");

                return audiencias;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }

        public async Task<List<GraficoAudienciaDto>> ConsultarGraficoAudiencia()
        {
            var dados = await _unitOfWork.AtaAudienciaRepository.GetGraficoAudienciaAsync();

            // Lista de todos os meses
            var meses = Enumerable.Range(1, 12);

            // Lista de tipos existentes
            var tipos = dados.Select(d => d.Tipo).Distinct();

            var resultado = new List<GraficoAudienciaDto>();

            foreach (var tipo in tipos)
            {
                foreach (var mes in meses)
                {
                    var item = dados.FirstOrDefault(d => d.Mes == mes && d.Tipo == tipo);
                    resultado.Add(new GraficoAudienciaDto
                    {
                        Mes = mes,
                        Tipo = tipo.ToString(), // converte int para string
                        Quantidade = item?.Quantidade ?? 0
                    });
                }
            }

            return resultado;
        }

        public async Task<PagedResult<AudienciaResponseDto>> ConsultarAudienciaComPaginacao(
int pageNumber,
int pageSize,
string? searchTerm = null)  // adiciona searchTerm
        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.AtaAudienciaRepository
                    .GetAudienciaCompletoComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<AudienciaResponseDto>
                    {
                        Items = new List<AudienciaResponseDto>(),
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
                throw new ApplicationException($"Erro ao consultar a Audiência: {ex.Message}", ex);
            }
        }

    }
}
