using AutoMapper;
using FastReport;
using FastReport.Export.PdfSimple;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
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
    public class NotificacaoIntimacaoDomainService : INotificacaoIntimacaoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public NotificacaoIntimacaoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<MemoryStream> ObterRelatorioNotificao(int codigo, string anoBase)
        {
            var notificacaoDto = await _unitOfWork.NotificaoIntimacaoRepository.getRelatorioNotificacao(codigo, anoBase);

            if (notificacaoDto == null)
                throw new Exception("Notificao/Intimação não encontrada");

            // Limpa o HTML gerado pelo Quill Editor
            notificacaoDto.Texto = notificacaoDto.Texto?.Replace("\r\n", "<br>").Replace("\n", "<br>");

            var report = new Report();
            report.Load("Reports/Notificacao.frx");

            report.RegisterData(new[] { notificacaoDto }, "Notificacao");
            report.GetDataSource("Notificacao").Enabled = true;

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
        public async Task<NotificacaoIntimacaoResponseDto> Criar(NotificacaoIntimacaoRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // validações do domínio
                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetById(request.IdReclamacao.Value);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamação informada não encontrada.");
                var reclamacaoExiste = await _unitOfWork.NotificaoIntimacaoRepository.NotificacaoExist(request.IdReclamacao.Value);
                if (reclamacaoExiste != null)
                    throw new ApplicationException("Reclamação não já cadastrada.");

                var paAdminExistente = await _unitOfWork.NotificaoIntimacaoRepository
                    .GetNumeroAnoProcessoAdministrativoAsync(request.NumeroProcesso, request.AnoProcesso);
                if (paAdminExistente != null)
                    throw new ApplicationException("Número de processo administrativo já cadastrado no sistema.");

                // criação da notificação
                var controle = _mapper.Map<ControleNotificacao>(request);
                int anoAtual = DateTime.Now.Year;
                var ano = await _unitOfWork.ControleNotificacaoIntimacaoRepository.GetAnoAtualAsync(anoAtual);
                var ultimoCodigo = await _unitOfWork.ControleNotificacaoIntimacaoRepository.GetUltimoCodigolAsync(anoAtual);

                controle.AnoBase = anoAtual.ToString();
                controle.Codigo = (ano == 0) ? 1 : ultimoCodigo + 1;
                controle.DataCadastro = DateTime.Now;

                await _unitOfWork.ControleNotificacaoIntimacaoRepository.AddAsync(controle);

                var notificacaoIntimacao = _mapper.Map<NotificacaoIntimacao>(request);
                notificacaoIntimacao.IdNotificacao = Guid.NewGuid();
                notificacaoIntimacao.IdReclamacao = reclamacao.IdReclamacao;
                notificacaoIntimacao.IdUsuario = usuario.IdUsuario;
                notificacaoIntimacao.IdControleNotificacao = controle.IdControleNotificacao;
                notificacaoIntimacao.DataCadastro = DateTime.Now;

                await _unitOfWork.NotificaoIntimacaoRepository.AddAsync(notificacaoIntimacao);

                await _unitOfWork.CommitAsync();

                var notificacaoCompleta = await _unitOfWork.NotificaoIntimacaoRepository
                    .GetNotificacaoIntimacaoComGrupoReclamantesAsync(notificacaoIntimacao.IdNotificacao.Value);

                return _mapper.Map<NotificacaoIntimacaoResponseDto>(notificacaoCompleta);
            }
            catch (ApplicationException)
            {
                await _unitOfWork.RollbackAsync();
                throw; // <-- relança a exceção original com a mensagem específica
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro inesperado ao criar a Notificação/Intimação.", ex);
            }
        }


        public async Task<NotificacaoIntimacaoResponseDto> ConsultarNotificacaoIntimacao(int codigo, string anobase)
        {
            try
            {
                var notificacao = await _unitOfWork.NotificaoIntimacaoRepository.GetConsultaNotificaoIntimacaoAsync(codigo, anobase);

                if (notificacao == null)
                    throw new ApplicationException("Notificacao/Intimação não encontrada.");


                return _mapper.Map<NotificacaoIntimacaoResponseDto>(notificacao);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<NotificacaoIntimacaoResponseDto>> ConsultarNotificacaoIntimacao()
        {
            try
            {
                var notificacao = await _unitOfWork.NotificaoIntimacaoRepository.GetConsultaNotificaoIntimacaoAsync();

                if (notificacao == null || !notificacao.Any())
                {
                    throw new ApplicationException("Notificacao/Intimação não encontrada.");
                }


                return notificacao;
            }

            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }
        public async Task<NotificacaoIntimacaoResponseDto> ConsultarNotificacaoIntimacao(Guid id)
        {
            try
            {
                var notificacao = await _unitOfWork.NotificaoIntimacaoRepository.GetConsultaNotificaoIntimacaoAsync(id);

                if (notificacao == null)
                    throw new ApplicationException("Notificacao/Intimação não encontrada.");


                return _mapper.Map<NotificacaoIntimacaoResponseDto>(notificacao);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<ReclamacaoResponseDto> ConsultarReclamacaoNotificacao(int codigo, string anoBase)
        {
            try
            {
                var reclamacao = await _unitOfWork.NotificaoIntimacaoRepository.ConsultarReclamacaoNotificacao(codigo, anoBase);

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

        public async Task<NotificacaoIntimacaoUpdateRequestDto> AlterarNotificacaoIntimacao(Guid id, NotificacaoIntimacaoUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var notificacaoIntimacao = await _unitOfWork.NotificaoIntimacaoRepository.GetById(id);
                if (notificacaoIntimacao == null)
                    throw new ApplicationException("Processo não encontrado.");

                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetById(request.IdReclamacao.Value);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamação não encontrada.");

               

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                var controle = await _unitOfWork.ControleNotificacaoIntimacaoRepository.GetById(request.IdControleNotificacao.Value);
                if (controle == null)
                    throw new ApplicationException("Controle notificação informado não encontrado.");
                //notificacaoIntimacao.IdControleNotificacao = controle.IdControleNotficacao;
                //  Buscar dados antes (com navegações completas)
                var NotificacaoAntes = await _unitOfWork.NotificaoIntimacaoRepository.ObterRelatorioNotificacaoUpdate(id);
                if (NotificacaoAntes == null)
                    throw new ApplicationException("Reclamação para histórico não encontrada.");

                var dadosAntes = new
                {

                    NotificacaoAntes.NumeroProcesso,
                    NotificacaoAntes.AnoProcesso,
                    NotificacaoAntes.TipoNotificacao,
                    NotificacaoAntes.Texto,

                    ControleNotificacao = NotificacaoAntes.ControleNotificacao.Codigo != null ? new
                    {
                        notificacaoIntimacao.ControleNotificacao.IdControleNotificacao,
                        NotificacaoAntes.ControleNotificacao.Codigo,
                        NotificacaoAntes.ControleNotificacao.AnoBase
                    } : null,
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null
                };

                // 4️⃣ Atualizar entidade com request
                _mapper.Map(request, notificacaoIntimacao);
                notificacaoIntimacao.IdUsuario = usuario.IdUsuario;
                notificacaoIntimacao.IdReclamacao = reclamacao.IdReclamacao;
                notificacaoIntimacao.IdControleNotificacao = controle.IdControleNotificacao;

                await _unitOfWork.NotificaoIntimacaoRepository.UpdateAsync(notificacaoIntimacao);

                // 5️⃣ Criar histórico
                var dadosDepois = new
                {

                    notificacaoIntimacao.NumeroProcesso,
                    notificacaoIntimacao.AnoProcesso,
                    notificacaoIntimacao.TipoNotificacao,
                    notificacaoIntimacao.Texto,

                    ControleNotificacao = notificacaoIntimacao.ControleNotificacao.Codigo != null ? new
                    {
                        notificacaoIntimacao.ControleNotificacao.IdControleNotificacao,
                        notificacaoIntimacao.ControleNotificacao.Codigo,
                        notificacaoIntimacao.ControleNotificacao.AnoBase
                    } : null,

                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null
                };

                // Garantir que os Guid não são nulos antes de criar histórico
                if (!notificacaoIntimacao.IdReclamacao.HasValue || !notificacaoIntimacao.IdUsuario.HasValue || !notificacaoIntimacao.IdControleNotificacao.HasValue)
                    throw new ApplicationException("Não é possível criar histórico: campos obrigatórios estão nulos.");

                var historico = new NotificacaoIntimacaoHistorico
                {
                    IdHistoricoNotificacaoIntimacao = Guid.NewGuid(),
                    IdNotificacao = notificacaoIntimacao.IdNotificacao.Value,
                    IdReclamacao = notificacaoIntimacao.IdReclamacao.Value,
                    IdUsuario = notificacaoIntimacao.IdUsuario.Value,
                    IdControleNotificacao = notificacaoIntimacao.IdControleNotificacao.Value,
                    DataAlteracao = DateTime.Now,
                    TipoAlteracao = "Edição",
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                await _unitOfWork.NotificacaoIntimacaoHistoricoRepository.AddAsync(historico);

                // 6️⃣ Commit único
                await _unitOfWork.CommitAsync();

                // 7️⃣ Retornar DTO atualizado
                return _mapper.Map<NotificacaoIntimacaoUpdateRequestDto>(notificacaoIntimacao);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<List<GraficoNotificacaoDto>> ConsultarGraficoNotificacao()
        {
            var dados = await _unitOfWork.NotificaoIntimacaoRepository.ConsultarGraficoNotificacaoAsync();

            return dados
                .Select(d => new GraficoNotificacaoDto
                {
                    Mes = d.Mes,
                    Tipo = d.Tipo,
                    Quantidade = d.Quantidade
                })
                .OrderBy(d => d.Mes)
                .ToList();
        }




    }

}
