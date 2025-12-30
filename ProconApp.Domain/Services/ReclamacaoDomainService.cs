using AutoMapper;
using FastReport;
using FastReport.Export.PdfSimple;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.Triagem;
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
    public class ReclamacaoDomainService : IReclamacaoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReclamacaoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ReclamacaoUpdateRequestDto> AlterarReclamacao(Guid id, ReclamacaoUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetByIdControleReclamacao(id);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamação não encontrada.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario!.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                // Buscar dados antes com relacionamentos completos
                var reclamacaoAntes = await _unitOfWork.ReclamacaoRepository.ObterRelatorioReclamacaoUpdate(id);
                if (reclamacaoAntes == null)
                    throw new ApplicationException("Reclamação para histórico não encontrada.");

                // Montar objeto detalhado para DadosAntes
                var dadosAntes = new
                {
                    reclamacaoAntes.Descricao,
                    reclamacaoAntes.DataReclamacao,
                    reclamacaoAntes.DataAtualizacao,
                    reclamacaoAntes.DataAudiencia,
                    ControleReclamacao = reclamacaoAntes.ControleReclamacao != null ? new
                    {
                        reclamacaoAntes.ControleReclamacao.Codigo,
                        reclamacaoAntes.ControleReclamacao.AnoBase
                    } : null,
                    Hora = reclamacaoAntes.Hora?.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
                    reclamacaoAntes.Finalizar,
                    grupoReclamadasAtendimento = reclamacaoAntes.GrupoReclamadasAtendimento?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesAtendimento = reclamacaoAntes.GrupoReclamantesAtendimento?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoFisico = reclamacaoAntes.GrupoRepresentanteAtendimentoFisico?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoJuridico = reclamacaoAntes.GrupoRepresentanteAtendimentoJuridico?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoArtigos = reclamacaoAntes.GrupoArtigosAtendimento?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),

                    // Representantes = reclamacaoAntes.Representantes?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null
                };

                // Atualizar entidade com dados do request
                _mapper.Map(request, reclamacao);
                reclamacao.IdUsuario = usuario.IdUsuario;
                reclamacao.DataAtualizacao = DateTime.Now;
                // Limpa as tags HTML incompatíveis antes de salvar
                request.Descricao = FunctionsHelper.AjustarTagsParaFastReport(request.Descricao);



                // Buscar dados atualizados com relacionamentos completos
                var reclamacaoDepois = await _unitOfWork.ReclamacaoRepository.ObterRelatorioReclamacaoUpdate(id);
                if (reclamacaoDepois == null)
                    throw new ApplicationException("Reclamação atualizada não encontrada.");

                // Montar objeto detalhado para DadosDepois
                var dadosDepois = new
                {
                    reclamacaoDepois.Descricao,
                    reclamacaoDepois.DataReclamacao,
                    reclamacaoDepois.DataAtualizacao,
                    reclamacaoDepois.DataAudiencia,
                    ControleReclamacao = reclamacaoDepois.ControleReclamacao != null ? new
                    {
                        reclamacaoDepois.ControleReclamacao.Codigo,
                        reclamacaoDepois.ControleReclamacao.AnoBase
                    } : null,
                    Hora = reclamacaoDepois.Hora?.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
                    reclamacaoDepois.Finalizar,
                    grupoReclamadasAtendimento = reclamacaoDepois.GrupoReclamadasAtendimento?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesAtendimento = reclamacaoDepois.GrupoReclamantesAtendimento?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoFisico = reclamacaoDepois.GrupoRepresentanteAtendimentoFisico?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    grupoRepresentanteAtendimentoJuridico = reclamacaoDepois.GrupoRepresentanteAtendimentoJuridico?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoArtigos = reclamacaoDepois.GrupoArtigosAtendimento?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    // Representantes = reclamacaoDepois.Representantes?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null
                };

                // Criar histórico
                var historico = new ReclamacaoHistorico
                {
                    IdHistoricoReclamacao = Guid.NewGuid(),
                    IdReclamacao = reclamacao.IdReclamacao!.Value,
                    IdUsuario = request.IdUsuario!.Value,
                    DataAlteracao = DateTime.Now,
                    TipoAlteracao = "Edição",
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                await _unitOfWork.ReclamacaoRepository.UpdateAsync(reclamacao);
                await _unitOfWork.HistoricoReclamacaoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                // Retorna DTO atualizado
                return _mapper.Map<ReclamacaoUpdateRequestDto>(reclamacaoDepois);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<HorarioDisponivelDto>> ConsultarHorariosDisponiveisAsync(DateTime dataInicial, DateTime dataFinal)
        {
            var reclamacoes = await _unitOfWork.ReclamacaoRepository
                .GetReclamacoesEntreDatasAsync(dataInicial, dataFinal);

            var horariosPossiveis = new List<HorarioDisponivelDto>();

            for (var data = dataInicial.Date; data <= dataFinal.Date; data = data.AddDays(1))
            {
                if (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
                    continue;
                // Gera horários de 30 em 30 minutos entre 08:00 e 17:00
                //   for (var hora = new TimeSpan(8, 0, 0); hora <= new TimeSpan(17, 0, 0); hora = hora.Add(TimeSpan.FromMinutes(30)))

                // Gera horários de hora em hora entre 08:00 e 17:00
                for (int hora = 8; hora <= 17; hora++)
                {
                    var horario = new TimeSpan(hora, 0, 0); // 08:00, 09:00, ..., 17:00

                    horariosPossiveis.Add(new HorarioDisponivelDto
                    {
                        DATAAUDIENCIA = data,
                        HORA = horario
                    });
                }
            }

            foreach (var reclamacao in reclamacoes)
            {
                if (reclamacao.DataAudiencia.HasValue && reclamacao.Hora.HasValue)
                {
                    var data = reclamacao.DataAudiencia.Value.Date;
                    var hora = reclamacao.Hora.Value;

                    // Remove os horários ocupados
                    horariosPossiveis.RemoveAll(h =>
                        h.DATAAUDIENCIA == data && h.HORA == hora
                    );
                }
            }

            return horariosPossiveis
                .OrderBy(h => h.DATAAUDIENCIA)
                .ThenBy(h => h.HORA)
                .ToList();
        }
        public async Task<ReclamacaoResponseDto> Criar(ReclamacaoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {

                var atendimento = await _unitOfWork.AtendimentoRepository.GetById(request.IdAtendimento.Value);

                if (atendimento == null)
                    throw new ApplicationException("AtendientoInexistenteo.");

                // Validação de Usuário
                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);

                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");



                // Criar ControleReclamacao com código e ano
                var controle = _mapper.Map<ControleReclamacao>(request);
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleReclamacaoRepository.GetAnoAtualAsync(anoAtual);
                var ultimoCodigo = await _unitOfWork.ControleReclamacaoRepository.GetUltimoCodigolAsync(anoAtual);

                // Limpa as tags HTML incompatíveis antes de salvar
                request.Descricao = FunctionsHelper.AjustarTagsParaFastReport(request.Descricao);

                controle.AnoBase = anoAtual.ToString();
                controle.Codigo = (ano == 0) ? 1 : ultimoCodigo + 1;
                controle.DataCadastro = DateTime.Now;

                await _unitOfWork.ControleReclamacaoRepository.AddAsync(controle);

                // Criar Reclamacao vinculada ao controle
                var reclamacao = _mapper.Map<Reclamacao>(request);
                reclamacao.IdReclamacao = Guid.NewGuid();
                reclamacao.IdControleReclamacao = controle.IdControleReclamacao;
                reclamacao.IdAtendimento = atendimento.IdAtendimento;
                reclamacao.IdUsuario = usuario.IdUsuario;
                reclamacao.Finalizar = (int?)Finalizar.Nao;
                reclamacao.DataReclamacao = DateTime.Now;

                if (!string.IsNullOrWhiteSpace(reclamacao.Descricao))
                {
                    // Substitui tanto \r\n (Windows) quanto \n (Linux/Mac) por <br>
                    reclamacao.Descricao = reclamacao.Descricao
                        .Replace("\r\n", "<br>")
                        .Replace("\n", "<br>")
                        .Replace("\r", "<br>");
                }
                await _unitOfWork.ReclamacaoRepository.AddAsync(reclamacao);


                await _unitOfWork.CommitAsync();

                var reclamacaoCompleta = await _unitOfWork.ReclamacaoRepository
                    .GetReclamacaoComGrupoReclamantesAsync(reclamacao.IdReclamacao.Value);

                return _mapper.Map<ReclamacaoResponseDto>(reclamacaoCompleta);
            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento de reclamacao para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar a reclamacao.", ex);
            }
        }
        public async Task<List<ReclamacaoResponseDto>> ConsultarReclamacao()
        {
            try
            {
                var reclamacoes = await _unitOfWork.ReclamacaoRepository.GetReclamacaoCompletaAsync();

                if (reclamacoes == null || !reclamacoes.Any())
                {
                    throw new InvalidOperationException("Nenhuma reclamação encontrada.");
                }

                return reclamacoes;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }
        //reclamao com paginação
        //public async Task<PagedResult<ReclamacaoResponseDto>> ConsultarReclamacaoComPaginacao(int pageNumber, int pageSize)
        //{
        //    try
        //    {
        //        var paged = await _unitOfWork.ReclamacaoRepository.GetReclamacaoCompletaComPaginacaoAsync(pageNumber, pageSize);

        //        if (paged == null || !paged.Items.Any())
        //            throw new InvalidOperationException("Nenhuma reclamação encontrada.");

        //        return paged;
        //    }
        //    catch (InvalidOperationException)
        //    {
        //        throw;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new ApplicationException("Erro ao consultar reclamação.", ex);
        //    }
        //}

        public async Task<PagedResult<ReclamacaoResponseDto>> ConsultarReclamacaoComPaginacao(
int pageNumber,
int pageSize,
string? searchTerm = null)  // adiciona searchTerm
        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.ReclamacaoRepository
                    .GetReclamacaoCompletoComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<ReclamacaoResponseDto>
                    {
                        Items = new List<ReclamacaoResponseDto>(),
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
                throw new ApplicationException("Erro ao consultar o Reclamação.", ex);
            }
        }


        public async Task<MemoryStream> ObterRelatorioReclamacao(int codigo, string anoBase)
        {
            var reclamacaoDto = await _unitOfWork.ReclamacaoRepository.ObterRelatorioReclamacao(codigo, anoBase);

            if (reclamacaoDto == null)
                throw new Exception("Reclamação não encontrada");

            // Limpa o HTML gerado pelo Quill Editor
            //var htmlLimpo = FunctionsHelper.LimparHtmlQuill(reclamacaoDto.Descricao);

            // Converte o HTML limpo para formato compatível com FastReport
            //var htmlFormatado = FunctionsHelper.ConverterHtmlParaFastReport(htmlLimpo);

            // Cria o objeto Reclamacao preenchendo com o HTML formatado e outras propriedades se necessário
            // var reclamacao = new Reclamacao
            // {
            // Exemplo: Codigo = reclamacaoDto.Codigo, // Descomente se quiser copiar outros campos
            //   Descricao = htmlFormatado,
            // Copie outras propriedades conforme sua classe
            // };
            reclamacaoDto.Descricao = reclamacaoDto.Descricao?.Replace("\r\n", "<br>").Replace("\n", "<br>");
            var report = new Report();
            report.Load("Reports/Reclamacao.frx");

            report.RegisterData(new[] { reclamacaoDto }, "Reclamacao");
            report.GetDataSource("Reclamacao").Enabled = true;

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
        public async Task<ReclamacaoResponseDto> ConsultarEditarReclamacao(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetReclamacaoConsultaEditcaoAsync(codigo, anoBase);

                if (reclamacao == null)
                    throw new ApplicationException("Pessoa não encontrada.");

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
        public async Task<ReclamacaoResponseDto> ConsultarReclamacao(Guid id)
        {
            try
            {
                var reclamacoes = await _unitOfWork.ReclamacaoRepository.GetReclamacaoCompletaAsync(id);

                if (reclamacoes == null)
                {
                    throw new InvalidOperationException("Nenhuma reclamação encontrada.");
                }

                return reclamacoes;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }

        public async Task<QuantidadeReclamacaoDto> ConsultarQuantidadeReclamacao(string? anoBase = null)
        {
            // Aqui você chama o repositório
            return await _unitOfWork.ReclamacaoRepository.GetQuantidadeReclamacaoAsync(anoBase);

        }

        public async Task<List<GraficoBarraReclamacaoDto>> ConsultarGraficoBarraReclamacao()
        {
            var dados = await _unitOfWork.ReclamacaoRepository.ConsultarGraficoBarraReclamacaoAsync();

            // Lista de todos os meses
            var meses = Enumerable.Range(1, 12);

            // Lista de tipos existentes
            var tipos = dados.Select(d => d.Tipo).Distinct();

            var resultado = new List<GraficoBarraReclamacaoDto>();

            foreach (var tipo in tipos)
            {
                foreach (var mes in meses)
                {
                    var item = dados.FirstOrDefault(d => d.Mes == mes && d.Tipo == tipo);
                    resultado.Add(new GraficoBarraReclamacaoDto
                    {
                        Mes = mes,
                        Tipo = tipo.ToString(), // converte int para string
                        Quantidade = item?.Quantidade ?? 0
                    });
                }
            }

            return resultado;
        }

        public async Task<List<ReclamacaoResponseDto>> Consultar5UltimasReclamacoes()
        {
            try
            {
                var reclamacoes = await _unitOfWork.ReclamacaoRepository.GetUltimas5ReclamacoesAsync();

                if (reclamacoes == null || !reclamacoes.Any())
                    throw new ApplicationException("Nenhuma reclamação encontrada.");

                return reclamacoes;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }


    }

}
