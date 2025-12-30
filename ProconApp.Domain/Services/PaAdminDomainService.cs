using AutoMapper;
using Microsoft.AspNetCore.Mvc.Formatters;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Helpers;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.PaAdmin;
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
    public class PaAdminDomainService : IPaAdimDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaAdminDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PaAdminResponseDto>> ConsultarPaAdmin()
        {

            try
            {
                var pas = await _unitOfWork.PaAdminRepository.GetPaAdminCompletoAsync();

                if (pas == null || !pas.Any())
                {
                    throw new InvalidOperationException("Nenhum Pa encontrada.");
                }

                return pas;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }


   

        public async Task<PaAdminResponseDto> Criar(PaAdminRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                #region Validações
                var pa = await _unitOfWork.PaAdminRepository.GetByNumeroAsync(request.PaNumero);
                if (pa != null)
                    throw new ApplicationException("Pa já cadastrado no sistema.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetById(request.IdReclamacao.Value);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamacao informada não encontrada.");

                var locais = await _unitOfWork.LocaisRepository.GetById(request.IdLocais.Value);
                if (locais == null)
                    throw new ApplicationException("Local informado não encontrado.");
                #endregion

                // Cadastrar PA
                var paAdmin = _mapper.Map<PaAdmin>(request);
                paAdmin.IdUsuario = usuario.IdUsuario;
                paAdmin.IdReclamacao = reclamacao.IdReclamacao;
                paAdmin.IdLocais = locais.IdLocais;
                paAdmin.Status = (int?)Status.Ativo;
                paAdmin.DataCadastro = DateTime.Now;

                await _unitOfWork.PaAdminRepository.AddAsync(paAdmin);
                await _unitOfWork.CommitAsync();

                // Busca a PA criada usando o Id da própria entidade salva
                var paCompleta = await _unitOfWork.PaAdminRepository.GetPaAdminCompletoAsync(paAdmin.IdPa.Value);

                return _mapper.Map<PaAdminResponseDto>(paCompleta);
            }
            catch (AutoMapperMappingException ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro no mapeamento de PA para resposta.", ex);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao criar a PA.", ex);
            }
        }
        public async Task<PaAdminUpdateRequestDto> AlterarPaAdmin(Guid id, PaAdminUpdateRequestDto request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1️⃣ Validar campos obrigatórios do request
                if (!request.IdReclamacao.HasValue)
                    throw new ApplicationException("IdReclamacao é obrigatório.");
                if (!request.IdUsuario.HasValue)
                    throw new ApplicationException("IdUsuario é obrigatório.");
                if (!request.IdLocais.HasValue)
                    throw new ApplicationException("IdLocais é obrigatório.");

                // 2️⃣ Buscar entidades no banco
                var paAdmin = await _unitOfWork.PaAdminRepository.GetById(id);
                if (paAdmin == null)
                    throw new ApplicationException("PaAdmin não encontrada.");

                var reclamacao = await _unitOfWork.ReclamacaoRepository.GetById(request.IdReclamacao.Value);
                if (reclamacao == null)
                    throw new ApplicationException("Reclamação não encontrada.");

                var usuario = await _unitOfWork.UsuarioRepository.GetById(request.IdUsuario.Value);
                if (usuario == null)
                    throw new ApplicationException("Usuário informado não encontrado.");

                var locais = await _unitOfWork.LocaisRepository.GetById(request.IdLocais.Value);
                if (locais == null)
                    throw new ApplicationException("Local informado não encontrado.");

                // 3️⃣ Buscar dados antes (com navegações completas)
                var paAdminAntes = await _unitOfWork.PaAdminRepository.ObterRelatorioPaAdminUpdate(id);
                if (paAdminAntes == null)
                    throw new ApplicationException("Reclamação para histórico não encontrada.");

                var dadosAntes = new
                {
                   paAdminAntes.PaNumero,
                    paAdminAntes.Ano,
                    ControleReclamacao = paAdminAntes.Reclamacao?.ControleReclamacao != null ? new
                    {
                        paAdminAntes.Reclamacao.ControleReclamacao.Codigo,
                        paAdminAntes.Reclamacao.ControleReclamacao.AnoBase
                    } : null,
                    Locais = paAdminAntes.Locais != null ? new
                    {
                        paAdminAntes.Locais.IdLocais,
                        paAdminAntes.Locais.NomeLocalizacao,
                    } : null,
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null
                };

                // 4️⃣ Atualizar entidade com request
                _mapper.Map(request, paAdmin);
                paAdmin.IdUsuario = usuario.IdUsuario;
                paAdmin.IdReclamacao = reclamacao.IdReclamacao;
                paAdmin.IdLocais = locais.IdLocais;

                await _unitOfWork.PaAdminRepository.UpdateAsync(paAdmin);

                // 5️⃣ Criar histórico
                var dadosDepois = new
                {
                  
                    paAdmin.PaNumero,
                    paAdmin.Ano,
                    ControleReclamacao = paAdmin.Reclamacao?.ControleReclamacao != null ? new
                    {
                        paAdmin.Reclamacao.ControleReclamacao.Codigo,
                        paAdmin.Reclamacao.ControleReclamacao.AnoBase
                    } : null,
                    Locais = paAdmin.Locais != null ? new
                    {
                        paAdmin.Locais.IdLocais,
                        paAdmin.Locais.NomeLocalizacao,
                    } : null,
                    Usuario = usuario != null ? new
                    {
                        usuario.IdUsuario,
                        usuario.Login,
                        NomePessoa = usuario.Pessoa?.Nome
                    } : null
                };

                // Garantir que os Guid não são nulos antes de criar histórico
                if (!paAdmin.IdReclamacao.HasValue || !paAdmin.IdUsuario.HasValue || !paAdmin.IdLocais.HasValue)
                    throw new ApplicationException("Não é possível criar histórico: campos obrigatórios estão nulos.");

                var historico = new PaAdminHistorico
                {
                    IdHistoricoPaAdmin = Guid.NewGuid(),
                    IdPa = paAdmin.IdPa.Value,
                    IdReclamacao = paAdmin.IdReclamacao.Value,
                    IdUsuario = paAdmin.IdUsuario.Value,
                    IdLocais = paAdmin.IdLocais.Value,
                    DataAlteracao = DateTime.Now,
                    TipoAlteracao = "Edição",
                    Observacoes = request.Observacoes,
                    DadosAntes = JsonSerializer.Serialize(dadosAntes),
                    DadosDepois = JsonSerializer.Serialize(dadosDepois)
                };

                await _unitOfWork.PaAdminHistoricoRepository.AddAsync(historico);

                // 6️⃣ Commit único
                await _unitOfWork.CommitAsync();

                // 7️⃣ Retornar DTO atualizado
                return _mapper.Map<PaAdminUpdateRequestDto>(paAdmin);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<ReclamacaoResponseDto> ConsultarReclamacaPa(int codigo, string anoBase)
        {
            try
            {
                var paAdmin = await _unitOfWork.PaAdminRepository.GetReclamacaoPa(codigo, anoBase);

                if (paAdmin == null)
                    throw new ApplicationException("Reclamacao não encontrada.");

                // Mapeia a pessoa encontrada para o DTO completo, incluindo sexo e endereço
                // return _mapper.Map<ReclamacaoResponseDto>(reclamacao);


                return _mapper.Map<ReclamacaoResponseDto>(paAdmin);

            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<PaAdminResponseDto> ConsultarPaAdmin(Guid id)
        {
            try
            {
                var paAdmin = await _unitOfWork.PaAdminRepository.GetPaAdminCompletoAsync(id);

                if (paAdmin == null)
                {
                    throw new InvalidOperationException("Nenhum Processo Administrativo encontrado.");
                }

                return paAdmin;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw new ApplicationException("Erro ao consultar reclamações.", ex);
            }
        }
        public async Task<List<GraficoBarraPaDto>> ConsultarGraficoBarraPa()
        {
            var dados = await _unitOfWork.PaAdminRepository.ConsultarGraficoBarraPaAsync();

            // Lista de todos os meses
            var meses = Enumerable.Range(1, 12);

            // Lista de tipos existentes
            var tipos = dados.Select(d => d.Tipo).Distinct();

            var resultado = new List<GraficoBarraPaDto>();

            foreach (var tipo in tipos)
            {
                foreach (var mes in meses)
                {
                    var item = dados.FirstOrDefault(d => d.Mes == mes);
                    resultado.Add(new GraficoBarraPaDto
                    {
                        Mes = mes,
                       //Tipo = tipo.ToString(), // converte int para string
                        Quantidade = item?.Quantidade ?? 0
                    });
                }
            }

            return resultado;
        }

    }
}

