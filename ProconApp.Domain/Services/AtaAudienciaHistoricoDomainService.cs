using AutoMapper;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.ControleAta;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProconApp.Domain.Services
{
    public class AtaAudienciaHistoricoDomainService : IAtaAudienciaHistoricoDomainService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public AtaAudienciaHistoricoDomainService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<AtaAudienciaHistoricoResponseDto>> ConsultarAtaAudienciaHistorico(Guid id)
        {
            try
            {
                var historicos = await _unitOfWork.HistoricoAtaAudienciaRepository.GetAtaAudienciaHistoricoComRelacionamentosAsync(id);

                var response = historicos.Select(h =>
                {
                    var dto = new AtaAudienciaHistoricoResponseDto
                    {
                        IdHistoricoAta = h.IdHistoricoAta,
                        IdAta = h.IdAta,
                        IdUsuario = h.IdUsuario,
                        IdAcordo=h.IdAcordo,                       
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
                        Acordos=h.Acordo != null ? new AcordosResponseDto
                        {
                            IdAcordo=h.Acordo.IdAcordo,
                            NomeAcordo=h.Acordo.NomeAcordo,
                        }:null,

                        ControleAta = h.AtaAudiencia?.ControleAta != null ? new ControleAtaResponseDto
                        {
                            Codigo = h.AtaAudiencia.ControleAta.Codigo,
                            AnoBase = h.AtaAudiencia.ControleAta.AnoBase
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
