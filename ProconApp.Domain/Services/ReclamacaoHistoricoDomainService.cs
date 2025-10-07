using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using System.Text.Json;


using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.usuario;


namespace ProconApp.Domain.Services
{
    public class ReclamacaoHistoricoDomainService : IReclamacaoHistoricoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReclamacaoHistoricoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<List<ReclamacaoHistoricoResponseDto>> ConsultarReclamacaoHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.HistoricoReclamacaoRepository
                    .GetReclamacaoHistoricoComRelacionamentosAsync(id);

                var response = historicos.Select(h =>
                {
                    var dto = new ReclamacaoHistoricoResponseDto
                    {
                        IdHistoricoReclamacao = h.IdHistoricoReclamacao,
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