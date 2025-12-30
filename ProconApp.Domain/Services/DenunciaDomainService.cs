using AutoMapper;
using FastReport;
using FastReport.Data;
using FastReport.Export.PdfSimple;
using FastReport.Utils;
using HtmlAgilityPack;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Setores;

using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class DenunciaDomainService : IDenunciaDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public DenunciaDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<DenunciaResponseDto> Criar(DenunciaRequestDto request)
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

                var controle = _mapper.Map<ControleDenuncia>(request);
                //  controle.IdControleAtendimento = Guid.NewGuid(); // ADICIONAR ESTA LINHA
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleDenunciaRepository.GetAnoAtualAsync(anoAtual);
                var ultimoCodigo = await _unitOfWork.ControleDenunciaRepository.GetUltimoCodigolAsync(anoAtual);

                controle.AnoBase = anoAtual.ToString();
                controle.Codigo = (ano == 0) ? 1 : ultimoCodigo + 1;
                controle.DataCadastro = DateTime.Now;

                await _unitOfWork.ControleDenunciaRepository.AddAsync(controle);
                #endregion

                #region 3 Criar Denuncia vinculada ao controle
                var denuncia = _mapper.Map<Denuncia>(request);
                denuncia.IdDenuncia = Guid.NewGuid();
                denuncia.IdControleDenuncia = controle.IdControleDenuncia;
                denuncia.IdUsuario = usuario.IdUsuario;
                denuncia.DataCadastro = DateTime.Now;
                // Aqui convertemos quebras de linha do textarea em <br> para o FastReport
                if (!string.IsNullOrWhiteSpace(denuncia.Denuncia_Fato))
                {
                    // Substitui tanto \r\n (Windows) quanto \n (Linux/Mac) por <br>
                    denuncia.Denuncia_Fato = denuncia.Denuncia_Fato
                        .Replace("\r\n", "<br>")
                        .Replace("\n", "<br>")
                        .Replace("\r", "<br>");
                }


                await _unitOfWork.DenunciaRepository.AddAsync(denuncia);
                #endregion

                #region 4  Adicionar Reclamantes
                foreach (var dto in request.GrupoReclamantesDenunciaRequest)
                {
                    var pessoa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamante);
                    if (pessoa == null)
                        throw new ApplicationException($"Reclamante com ID {dto.IdReclamante} não encontrado.");

                    await _unitOfWork.GrupoReclamantesDenunciaRepository.AddAsync(new GrupoReclamantesDenuncia
                    {
                        IdDenuncia = denuncia.IdDenuncia.Value,
                        IdReclamante = pessoa.IdPessoa.Value
                    });
                }
                #endregion


                #region 5 Adicionar Reclamadas
                foreach (var dto in request.GrupoReclamadasDenunciaRequest)
                {
                    var empresa = await _unitOfWork.PessoaRepository.GetByIdAsync(dto.IdReclamada);
                    if (empresa == null)
                        throw new ApplicationException($"Reclamada com ID {dto.IdReclamada} não encontrada.");

                    await _unitOfWork.GrupoReclamadasDenunciaRepository.AddAsync(new GrupoReclamadasDenuncia
                    {
                        IdDenuncia = denuncia.IdDenuncia.Value,
                        IdReclamada = empresa.IdPessoa.Value
                    });
                }

                #endregion


                #region Cadastrar lista de argigos
                foreach (var dto in request.GrupoArtigoDenunciaRequest)
                {
                    var artigo = await _unitOfWork.ArtigoRepository.GetByIdAsync(dto.idArtigo);
                    if (artigo == null)
                        throw new ApplicationException($"Artigo com ID {dto.idArtigo} não encontrado.");

                    await _unitOfWork.GrupoArtigoDenunciaRepository.AddAsync(new GrupoArtigosDenuncia
                    {
                        IdDenuncia = denuncia.IdDenuncia.Value,
                        IdArtigo = artigo.IdArtigo.Value
                    });
                }
                #endregion

                #region 6 Comitar e salvar os dados
                await _unitOfWork.CommitAsync();
                #endregion
                #region 7 Retornar os dados em tela
                var denunciaCompleto = await _unitOfWork.DenunciaRepository
                    .GetDenunciaComGrupoReclamantesAsync(denuncia.IdDenuncia.Value);

                return _mapper.Map<DenunciaResponseDto>(denunciaCompleto);
                #endregion
            }
            #region 8 retonar possiveis erros
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento da denúncia para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar o denúncia.", ex);
            }
            #endregion
        }

        public async Task<List<DenunciaResponseDto>> ConsultarDenuncia()
        {

            try
            {
                var denuncia = await _unitOfWork.DenunciaRepository.GetDenunciaCompletaAsync();

                if (denuncia == null || !denuncia.Any())
                {
                    throw new InvalidOperationException("Nenhum Denúncia encontrado.");
                }

                return denuncia;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }
        public async Task<DenunciaUpdateRequestDto> AlterarDenuncia(Guid id, DenunciaUpdateRequestDto request)
        {
            if (request == null)
                throw new ApplicationException("Requisição inválida.");

            if (!request.IdUsuario.HasValue)
                throw new ApplicationException("Id do usuário é obrigatório.");


            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // --- 1 - Buscar atendimento e usuário ---
                var denuncia = await _unitOfWork.DenunciaRepository.GetByIdControleDenuncia(id);
                if (denuncia == null)
                    throw new ApplicationException("Atendimento não encontrado.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                // --- 2 - Obter dados antes para histórico ---
                var denunciaAntes = await _unitOfWork.DenunciaRepository.ObterRelatorioDenunciaUpdate(id);
                if (denunciaAntes == null)
                    throw new ApplicationException("Denúncia para histórico não encontrado.");

                var dadosAntes = new
                {
                    Denuncia_Fato = denunciaAntes.Denuncia_Fato ?? string.Empty,
                    denunciaAntes.DataCadastro,
                    denunciaAntes.DataAtualizacao,
                    ControleDenuncia = denunciaAntes.ControleDenuncia != null ? new
                    {
                        denunciaAntes.ControleDenuncia.Codigo,
                        denunciaAntes.ControleDenuncia.AnoBase
                    } : null,
                    grupoReclamadasDenuncia = denunciaAntes.GrupoReclamadasDenuncia?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesDenuncia = denunciaAntes.GrupoReclamantesDenuncia?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    GrupoArtigosDenuncia = denunciaAntes.GrupoArtigosDenuncia?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    Usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    },

                };

                // --- 3 - Mapear campos do DTO para entidade ---
                _mapper.Map(request, denuncia);
                denuncia.IdUsuario = usuario.IdUsuario;
                denuncia.DataAtualizacao = DateTime.Now;

                // --- 4 - Atualizar prazo se for Dilação de Prazo ---


                if (!denuncia.IdDenuncia.HasValue)
                    throw new ApplicationException("Denúncia sem identificador válido.");

                // --- 5 - Obter dados depois para histórico ---
                var denunciaDepois = await _unitOfWork.DenunciaRepository.ObterRelatorioDenunciaUpdate(id);
                if (denunciaDepois == null)
                    throw new ApplicationException("Atendimento atualizado não encontrado.");

                var dadosDepois = new
                {
                    Denuncia_Fato = denunciaDepois.Denuncia_Fato ?? string.Empty,
                    denunciaDepois.DataCadastro,
                    denunciaDepois.DataAtualizacao,
                    ControleDenuncia = denunciaDepois.ControleDenuncia != null ? new
                    {
                        denunciaDepois.ControleDenuncia.Codigo,
                        denunciaDepois.ControleDenuncia.AnoBase
                    } : null,
                    grupoReclamadasDenuncia = denunciaDepois.GrupoReclamadasDenuncia?.Select(r => r.PessoaJuridica?.Nome).Where(n => n != null).ToList(),
                    grupoReclamantesDenuncia = denunciaDepois.GrupoReclamantesDenuncia?.Select(r => r.PessoaFisica?.Nome).Where(n => n != null).ToList(),
                    GrupoArtigosDenuncia = denunciaDepois.GrupoArtigosDenuncia?.Select(r => r.Artigo?.Titulo).Where(n => n != null).ToList(),
                    Usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    }
                };


                // --- 6 - Criar histórico ---
                var historico = new DenunciaHistorico
                {
                    IdHistoricoDenuncia = Guid.NewGuid(),
                    IdDenuncia = denuncia.IdDenuncia.Value,
                    IdUsuario = request.IdUsuario.Value,                   
                    DataAtualizacao = DateTime.Now,                  
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                // --- 7 - Salvar alterações ---
                await _unitOfWork.DenunciaRepository.UpdateAsync(denuncia);
                await _unitOfWork.DenunciaHistoricoRepository.AddAsync(historico);
                await _unitOfWork.CommitAsync();

                // --- 8 - Retornar DTO atualizado ---
                // --- 8 - Retornar DTO atualizado ---
                var (codigoNullable, anoBase) = await _unitOfWork.DenunciaRepository.ObterCodigoEAnoBaseAsync(denuncia.IdDenuncia.Value);

                int codigo = codigoNullable ?? 0; // ou outro valor padrão
                request.Codigo = codigo;
                request.AnoBase = anoBase;

                return request;

            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento do denuncia para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao atualizar o Denuncia.", ex);
            }
        }


        public async Task<MemoryStream> ObterRelatorioDenuncia(int codigo, string anoBase)
        {
            var denuncia = await _unitOfWork.DenunciaRepository.ObterRelatorioDenunciaPdf(codigo, anoBase);

            if (denuncia == null)
                throw new Exception("Denúncia não encontrada");

            // Converte o texto de campo simples para HTML básico interpretável
            denuncia.Denuncia_Fato = denuncia.Denuncia_Fato?.Replace("\r\n", "<br>").Replace("\n", "<br>");

            var report = new Report();
            report.Load("Reports/Denuncia.frx");

            report.RegisterData(new[] { denuncia }, "Denuncia");

            report.SetParameterValue("Codigo", codigo);
            report.SetParameterValue("AnoBase", anoBase);

            report.Prepare();

            using var memoryStream = new MemoryStream();
            var pdfExport = new PDFSimpleExport();
            report.Export(pdfExport, memoryStream);
            memoryStream.Position = 0;

            return memoryStream;
        }


        public async Task<DenunciaResponseDto> ConsultarPorId(Guid idDenuncia)
        {
            try
            {
                var denuncias = await _unitOfWork.DenunciaRepository.GetDenunciaCompletaByIdAsync(idDenuncia);

                if (denuncias == null || !denuncias.Any())
                {
                    throw new InvalidOperationException("Nenhuma denúncia encontrada para o ID informado.");
                }

                // Retorna apenas o primeiro (ou único) item da lista
                return denuncias.First();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar denúncia.", ex);
            }
        }
        public async Task<PagedResult<DenunciaResponseDto>> ConsultarDenunciaComPaginacao(
     int pageNumber,
     int pageSize,
     string? searchTerm = null)  // adiciona searchTerm
        {
            try
            {
                // chama o repositório passando os parâmetros de paginação e filtro
                var paged = await _unitOfWork.DenunciaRepository
                    .GetDenunciaCompletoComPaginacaoAsync(pageNumber, pageSize, searchTerm);

                // se não houver resultados, retorna um PagedResult vazio
                if (paged == null || !paged.Items.Any())
                {
                    return new PagedResult<DenunciaResponseDto>
                    {
                        Items = new List<DenunciaResponseDto>(),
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
                throw new ApplicationException("Erro ao consultar denúncias.", ex);
            }
        }
        public static class HtmlToPlainTextConverter
        {
            public static string Convert(string html)
            {
                if (string.IsNullOrEmpty(html))
                    return string.Empty;

                // Usa o HtmlAgilityPack para interpretar o HTML
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                // Substitui <br> e <p> por quebras de linha
                foreach (var br in doc.DocumentNode.SelectNodes("//br|//p") ?? Enumerable.Empty<HtmlNode>())
                    br.ParentNode.ReplaceChild(HtmlNode.CreateNode("\n"), br);

                // Substitui <li> por marcador de lista
                foreach (var li in doc.DocumentNode.SelectNodes("//li") ?? Enumerable.Empty<HtmlNode>())
                    li.ParentNode.ReplaceChild(HtmlNode.CreateNode($"• {li.InnerText}\n"), li);

                // Remove o resto das tags
                string text = Regex.Replace(doc.DocumentNode.InnerText, @"\s+", " ").Trim();

                return System.Web.HttpUtility.HtmlDecode(text);
            }
        }

    }
}
