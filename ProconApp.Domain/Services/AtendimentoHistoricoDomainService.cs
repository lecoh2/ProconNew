using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.ControleAtendimentos;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class AtendimentoHistoricoDomainService : IAtendimentoHistoricoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AtendimentoHistoricoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<List<AtendimentoHistoricoResponseDto>> ConsultarAtendimentoHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.AtendimentoHistoricoRepository
                    .GetAtendimentoHistoricoComRelacionamentosAsync(id);

                var response = historicos.Select(h =>
                {
                    var dto = new AtendimentoHistoricoResponseDto
                    {
                        IdHistoricoAtendimento = h.IdHistoricoAtendimento,
                        IdAtendimento = h.IdAtendimento,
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

                        ControleAtendimento = h.Atendimento?.ControleAtendimento != null ? new ControleAtendimentoResponseDto
                        {
                            Codigo = h.Atendimento.ControleAtendimento.Codigo,
                            AnoBase = h.Atendimento.ControleAtendimento.AnoBase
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