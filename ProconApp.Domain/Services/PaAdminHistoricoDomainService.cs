using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.Locais;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class PaAdminHistoricoDomainService : IPaAdminHistoricoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PaAdminHistoricoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<List<PaAdminHistoricoResponseDto>> ConsultarPaAdminHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.PaAdminHistoricoRepository
                    .GetPaAdminHistoricoComRelacionamentosAsync(id);
                var response = historicos.Select(h =>
                {
                    var dto = new PaAdminHistoricoResponseDto
                    {
                        IdHistoricoPaAdmin = h.IdHistoricoPaAdmin,
                        IdReclamacao = h.IdReclamacao,
                        IdUsuario = h.IdUsuario,
                        DataAlteracao = h.DataAlteracao,
                        TipoAlteracao = h.TipoAlteracao,
                        Observacoes = h.Observacoes,
                        DadosAntes = h.DadosAntes,
                        DadosDepois = h.DadosDepois,
                        DadosAntesObj = string.IsNullOrEmpty(h.DadosAntes) ? null :
                            JsonSerializer.Deserialize<Dictionary<string, object>>(h.DadosAntes),
                        DadosDepoisObj = string.IsNullOrEmpty(h.DadosDepois) ? null :
                            JsonSerializer.Deserialize<Dictionary<string, object>>(h.DadosDepois),
                        Usuario = h.Usuario != null ? new UsuarioResponseDto
                        {
                            IdUsuario = h.Usuario.IdUsuario,
                            Login = h.Usuario.Login,
                            NomeUsuario = h.Usuario.Pessoa?.Nome
                        } : null,
                        ControleReclamacao = h.Reclamacao?.ControleReclamacao != null ? new ControleReclamacaoResponseDto
                        {
                            Codigo = h.Reclamacao.ControleReclamacao.Codigo,
                            AnoBase = h.Reclamacao.ControleReclamacao.AnoBase
                        } : null,
                        Locais = h.Locais?.IdLocais != null ? new LocaisResponseDto
                        {
                            IdLocais = h.Locais.IdLocais,
                            NomeLocalizacao = h.Locais.NomeLocalizacao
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