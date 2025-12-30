using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    public class AtaAudienciaRepository : BaseRepository<AtaAudiencia, Guid>, IAtaAudienciaRepository
    {
        public AtaAudienciaRepository(SqlServerContext context) : base(context)
        {
        }
        public async Task<AtaAudiencia> GetById(Guid idReclamacao)
        {
            return await _context.Set<AtaAudiencia>()
                .FirstOrDefaultAsync(a => a.IdReclamacao == idReclamacao);
        }
        public async Task<AtaAudiencia> GetByIdControleAudiencia(Guid idAtaAudiencia)
        {
            return await _context.Set<AtaAudiencia>()
                .FirstOrDefaultAsync(r => r.IdAta == idAtaAudiencia);
        }
        public async Task<AudienciaResponseDto> GetAudienciComGrupoAsync(Guid idAtaAudiencia)
        {
            var ata = await _context.AtaAudiencia
                .Include(a => a.ControleAta)
                .Include(a => a.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .FirstOrDefaultAsync(a => a.IdAta == idAtaAudiencia);

            if (ata == null)
                return null;

            return new AudienciaResponseDto
            {
                Codigo = ata.ControleAta?.Codigo.ToString(),
                AnoBase = ata.ControleAta?.AnoBase,
                Fato = ata.Fato,
                DataFinal = ata.DataFinal,
                Hora = ata.Hora?.ToString(@"hh\:mm"),

                // Reclamantes
                Reclamantes = ata.Reclamacao?.GrupoReclamantesAtendimento
                    .Select(gr => gr.PessoaFisica?.Nome)
                    .ToList(),

                CpfReclamantes = ata.Reclamacao?.GrupoReclamantesAtendimento
                    .Select(gr => gr.PessoaFisica?.Cpf ?? "")
                    .ToList(),

                // Reclamadas
                Reclamadas = ata.Reclamacao?.GrupoReclamadasAtendimento
                    .Select(gr => gr.PessoaJuridica?.Nome)
                    .ToList(),

                CnpjReclamadas = ata.Reclamacao?.GrupoReclamadasAtendimento
                    .Select(gr => gr.PessoaJuridica?.Cnpj ?? "")
                    .ToList(),

                // Usuário
                Usuario = ata.Usuario?.Pessoa?.Nome
            };
        }
        public async Task<AudienciaResponseDto> GetAudienciaConsultaEditcaoAsync(Guid id)
        {
            var resultado = await _context.AtaAudiencia
                .Include(r => r.ControleAta)
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimento)
                            .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoReclamadasAtendimento)
                            .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                            .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                            .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoArtigosAtendimento)
                            .ThenInclude(rep => rep.Artigo)
                .Include(r => r.Acordos)
                .Where(r => r.IdAta == id)
                .Select(r => new AudienciaResponseDto
                {
                    IdAta = r.IdAta,
                    Codigo = r.ControleAta.Codigo.ToString(),
                    AnoBase = r.ControleAta.AnoBase,
                    CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                    AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,
                    Fato = r.Fato,
                    DataFinal = r.DataFinal,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    IdReclamacao = r.IdReclamacao,
                    IdAcordo = r.IdAcordo,
                    NomeAcordo = r.Acordos.NomeAcordo,
                    Prazo = r.Prazo,
                    Dias = r.Dias,
                    DataCadastro = r.DataCadastro,
                    IdAtendimento = r.Reclamacao.IdAtendimento,
                    CodigoAtendimento = r.Reclamacao.Atendimento.ControleAtendimento.Codigo,
                    AnoBaseAtendimento = r.Reclamacao.Atendimento.ControleAtendimento.AnoBase,

                    grupoReclamantesAtendimento = r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome).ToList(),

                    grupoReclamadasAtendimento = r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome).ToList(),

                    grupoReclamantesAtendimentoCpf = r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                        .Select(rep => rep.PessoaFisica.Cpf).ToList(),

                    grupoReclamadasAtendimentoCnpj = r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                        .Select(rep => rep.PessoaJuridica.Cnpj?? "").ToList(),

          


                    grupoArtigos = r.Reclamacao.Atendimento.GrupoArtigosAtendimento
                        .Select(rep => rep.Artigo.Titulo ?? "").ToList(),

                    Usuario = r.Usuario.Pessoa.Nome,
                    Reclamacao = r.Reclamacao.Descricao,
                })
                .FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<AudienciaResponseDto> GetAudienciaConsultaEditcaoCodigoAnoAsync(int codigo, string anoBase)
        {
            var resultado = await _context.AtaAudiencia
                .Include(r => r.ControleAta)
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)
                              .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.Acordos) // <--- Inclui o acordo
                .Where(r => r.ControleAta.Codigo == codigo && r.ControleAta.AnoBase == anoBase)

                .Select(r => new AudienciaResponseDto
                {
                    IdAta = r.IdAta,
                    Codigo = r.ControleAta.Codigo.ToString(),
                    AnoBase = r.ControleAta.AnoBase,
                    CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                    AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,
                    Fato = r.Fato,
                    DataFinal = r.DataFinal,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    IdReclamacao = r.IdReclamacao,
                    IdAcordo = r.IdAcordo,
                    NomeAcordo = r.Acordos.NomeAcordo,
                    Prazo = r.Prazo,
                    Dias = r.Dias,
                    DataCadastro = r.DataCadastro,

                    Reclamantes = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    CpfReclamantes = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Cpf ?? "")
                        .ToList(),

                    Reclamadas = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    CnpjReclamadas = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                        .ToList(),

                    grupoRepresentanteAtendimentoFisico = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(rep => rep.PessoaFisica.Nome)
                        .ToList(),

                    grupoRepresentanteAtendimentoFisicoCpf = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(rep => rep.PessoaFisica.Cpf ?? "")
                        .ToList(),
                    grupoRepresentanteAtendimentoJuridica = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(rep => rep.PessoaJuridica.Nome)
                        .ToList(),

                    grupoRepresentanteAtendimentoJuridicoCnpj = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(rep => rep.PessoaJuridica.Cnpj ?? "")
                        .ToList(),

                    Usuario = r.Usuario.Pessoa.Nome,
                    Reclamacao = r.Reclamacao.Descricao,

                    // 🆕 Campos do Acordo


                })
                .FirstOrDefaultAsync();

            return resultado;
        }
        public async Task<List<AudienciaResponseDto>> GetAudienciaConsultaAsync()
        {
            var resultado = await _context.AtaAudiencia
               .Include(r => r.ControleAta)
               .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
               .Include(r => r.Reclamacao)
                   .ThenInclude(rec => rec.Atendimento)
                       .ThenInclude(a => a.GrupoReclamantesAtendimento)
                           .ThenInclude(gr => gr.PessoaFisica)
               .Include(r => r.Reclamacao)
                   .ThenInclude(rec => rec.Atendimento)
                       .ThenInclude(a => a.GrupoReclamadasAtendimento)
                           .ThenInclude(gr => gr.PessoaJuridica)
               .Include(r => r.Reclamacao)
                   .ThenInclude(rec => rec.Atendimento)
                       .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                           .ThenInclude(rep => rep.PessoaFisica)
               .Include(r => r.Reclamacao)
                   .ThenInclude(rec => rec.Atendimento)
                       .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                           .ThenInclude(rep => rep.PessoaJuridica)
               .Include(r => r.Reclamacao)
                   .ThenInclude(rec => rec.Atendimento)
                       .ThenInclude(a => a.GrupoArtigosAtendimento)
                           .ThenInclude(rep => rep.Artigo)
               .Include(r => r.Acordos)
            
               .Select(r => new AudienciaResponseDto
               {
                   IdAta = r.IdAta,
                   Codigo = r.ControleAta.Codigo.ToString(),
                   AnoBase = r.ControleAta.AnoBase,
                   CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                   AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,
                   Fato = r.Fato,
                   DataFinal = r.DataFinal,
                   Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                   IdReclamacao = r.IdReclamacao,
                   IdAcordo = r.IdAcordo,
                   NomeAcordo = r.Acordos.NomeAcordo,
                   Prazo = r.Prazo,
                   Dias = r.Dias,
                   DataCadastro = r.DataCadastro,
                   IdAtendimento = r.Reclamacao.IdAtendimento,
                   CodigoAtendimento = r.Reclamacao.Atendimento.ControleAtendimento.Codigo,
                   AnoBaseAtendimento = r.Reclamacao.Atendimento.ControleAtendimento.AnoBase,

                   grupoReclamantesAtendimento = r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                       .Select(gr => gr.PessoaFisica.Nome).ToList(),

                   grupoReclamadasAtendimento = r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                       .Select(gr => gr.PessoaJuridica.Nome).ToList(),

                   grupoRepresentanteAtendimentoFisico = r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                       .Select(rep => rep.PessoaFisica.Nome).ToList(),

                   grupoRepresentanteAtendimentoFisicoCpf = r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                       .Select(rep => rep.PessoaFisica.Cpf ?? "").ToList(),

                   grupoRepresentanteAtendimentoJuridico = r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                       .Select(rep => rep.PessoaJuridica.Nome).ToList(),

                   grupoRepresentanteAtendimentoJuridicoCnpj = r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                       .Select(rep => rep.PessoaJuridica.Cnpj ?? "").ToList(),

                   grupoArtigos = r.Reclamacao.Atendimento.GrupoArtigosAtendimento
                       .Select(rep => rep.Artigo.Titulo ?? "").ToList(),

                   Usuario = r.Usuario.Pessoa.Nome,
                   Reclamacao = r.Reclamacao.Descricao,
               
                })
                .ToListAsync();

            return resultado;
        }


        public async Task<List<AudienciaResponseDto>> GetConsultaAudienciaPorPeriodosAsync(DateTime dtInicial, DateTime dtFinal)
        {
            var resultado = await _context.AtaAudiencia
                .Include(r => r.ControleAta)
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)
                             .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)
                .Where(r => r.DataCadastro >= dtInicial && r.DataCadastro <= dtFinal)
                .Select(r => new AudienciaResponseDto
                {
                    IdAta = r.IdAta,
                    Codigo = r.ControleAta.Codigo.ToString(),
                    AnoBase = r.ControleAta.AnoBase,
                    Fato = r.Fato,
                    DataFinal = r.DataFinal,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    IdReclamacao = r.Reclamacao.IdReclamacao,
                    Reclamantes = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    CpfReclamantes = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Cpf ?? "")
                        .ToList(),

                    Reclamadas = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    CnpjReclamadas = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                        .ToList(),

                    grupoRepresentanteAtendimentoFisico = r.Reclamacao.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome)
                        .ToList(),

                    grupoRepresentanteAtendimentoFisicoCpf = r.Reclamacao.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Cpf ?? "")
                        .ToList(),
                    grupoRepresentanteAtendimentoJuridico = r.Reclamacao.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome)
                        .ToList(),

                    grupoRepresentanteAtendimentoJuridicoCnpj = r.Reclamacao.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Cnpj ?? "")
                        .ToList(),

                    Usuario = r.Usuario.Pessoa.Nome,
                    Reclamacao = r.Reclamacao.Descricao
                })
                .ToListAsync();

            return resultado;
        }
        public async Task<AtaAudiencia> GetRelatorioAudienciaUpdate(Guid idAta)
        {
            return await _context.AtaAudiencia
                .Include(a => a.ControleAta)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rp => rp.PessoaFisica)
                             .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rp => rp.PessoaJuridica)
                .Include(a => a.Acordos) // ✅ Este é o include que estava faltando
                .FirstOrDefaultAsync(a => a.IdAta == idAta);
        }
        public async Task<ReclamacaoResponseDto>
GetReclamacaoAudiencia(int codigo, string anoBase)
        {
            var resultado = await _context.Reclamacao
                .AsNoTracking()
                .Include(r => r.ControleReclamacao)
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoArtigosAtendimento)
                        .ThenInclude(ga => ga.Artigo)
                .Where(r =>
                    r.ControleReclamacao.Codigo == codigo &&
                    r.ControleReclamacao.AnoBase == anoBase)
                .Select(r => new ReclamacaoResponseDto
                {
                    IdReclamacao = r.IdReclamacao,
                    Codigo = r.ControleReclamacao.Codigo,
                    AnoBase = r.ControleReclamacao.AnoBase,

                    IdAtendimento = r.IdAtendimento,
                    CodigoAtendimento = r.Atendimento.ControleAtendimento.Codigo,
                    AnoBaseAtendimento = r.Atendimento.ControleAtendimento.AnoBase,

                    Descricao = r.Descricao,
                    DataAudiencia = r.DataAudiencia,
                    DataReclamacao = r.DataReclamacao,
                    DataAtendimento = r.Atendimento.DataCadastro,

                    Hora = r.Hora.HasValue
                        ? r.Hora.Value.ToString(@"hh\:mm")
                        : null,

                    // =========================
                    // 🔹 RECLAMANTES (PF -> PJ)
                    // =========================

                    GrupoReclamantesAtendimento =
                        r.Atendimento.GrupoReclamantesAtendimento.Any()
                            ? r.Atendimento.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Nome)
                                .ToList()
                            : r.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Atendimento.GrupoReclamantesAtendimento.Any()
                            ? r.Atendimento.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Cpf)
                                .ToList()
                                : r.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Cnpj)
                                .ToList(),

                    // =========================
                    // 🔹 RECLAMADAS (PJ)
                    // =========================

                    GrupoReclamadasAtendimento =
                        r.Atendimento.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoReclamadasAtendimentoCnpj =
                        r.Atendimento.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    // =========================
                    // 🔹 REPRESENTANTES PF
                    // =========================

                    GrupoRepresentanteAtendimentoFisico =
                        r.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Select(rep => rep.PessoaFisica.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
                        r.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Select(rep => rep.PessoaFisica.Cpf ?? "")
                            .ToList(),

                    // =========================
                    // 🔹 REPRESENTANTES PJ
                    // =========================

                    GrupoRepresentanteAtendimentoJuridica =
                        r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Select(rep => rep.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Select(rep => rep.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    // =========================
                    // 🔹 ARTIGOS
                    // =========================

                    GrupoArtigos =
                        r.Atendimento.GrupoArtigosAtendimento
                            .Where(ga => ga.Artigo != null)
                            .Select(ga => ga.Artigo.Titulo)
                            .Distinct()
                            .ToList(),

                    // =========================
                    // 🔹 USUÁRIOS
                    // =========================

                    Usuario = r.Usuario.Pessoa.Nome,
                    IdUsuario = r.Usuario.IdUsuario,
                    UsuarioAtendimento = r.Atendimento.Usuario.Pessoa.Nome,

                    JaVirouAudiencia =
                        _context.AtaAudiencia.Any(a => a.IdReclamacao == r.IdReclamacao)
                })
                .FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<ReclamacaoResponseDto> GetReclamacaoAudiencia2(int codigo, string anoBase)
        {
            var resultado = await _context.Reclamacao
                .Include(r => r.ControleReclamacao)
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoArtigosAtendimento)
                        .ThenInclude(ga => ga.Artigo)
                .Where(r => r.ControleReclamacao.Codigo == codigo && r.ControleReclamacao.AnoBase == anoBase)
                .Select(r => new ReclamacaoResponseDto
                {
                    IdReclamacao = r.IdReclamacao,
                    Codigo = r.ControleReclamacao.Codigo,
                    AnoBase = r.ControleReclamacao.AnoBase,
                    IdAtendimento = r.IdAtendimento,
                    CodigoAtendimento = r.Atendimento.ControleAtendimento.Codigo,
                    AnoBaseAtendimento = r.Atendimento.ControleAtendimento.AnoBase,
                    Descricao = r.Descricao,
                    DataAudiencia = r.DataAudiencia,
                    DataReclamacao = r.DataReclamacao,
                    DataAtendimento = r.Atendimento.DataCadastro,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,

                    GrupoReclamantesAtendimento = r.Atendimento.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome).ToList(),
                    GrupoReclamantesAtendimentoCpf = r.Atendimento.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),

                    GrupoReclamadasAtendimento = r.Atendimento.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = r.Atendimento.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    GrupoRepresentanteAtendimentoFisico = r.Atendimento.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome).ToList(),
                    GrupoRepresentanteAtendimentoFisicoCpf = r.Atendimento.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Cpf ?? "").ToList(),

                    GrupoRepresentanteAtendimentoJuridica = r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome).ToList(),
                    GrupoRepresentanteAtendimentoJuridicaCnpj = r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Cnpj ?? "").ToList(),

                    GrupoArtigos = r.Atendimento.GrupoArtigosAtendimento
                        .Where(ga => ga.Artigo != null)
                        .Select(ga => ga.Artigo.Titulo).ToList(),

                    Usuario = r.Usuario.Pessoa.Nome,
                    IdUsuario = r.Usuario.IdUsuario,
                    UsuarioAtendimento = r.Atendimento.Usuario.Pessoa.Nome,
                    JaVirouAudiencia = _context.AtaAudiencia.Any(a => a.IdReclamacao == r.IdReclamacao)
                })
                .FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<AudienciaResponseDto> ObterRelatorioAudiencia(int codigo, string anoBase)
        {
            return await _context.AtaAudiencia
                .Include(r => r.ControleAta)
                .Include(r => r.Reclamacao)
                    .ThenInclude(re => re.Usuario)
                        .ThenInclude(u => u.Pessoa)
                .Include(r => r.Reclamacao)
                    .ThenInclude(re => re.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(re => re.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Acordos)
                .Where(r => r.ControleAta.Codigo == codigo && r.ControleAta.AnoBase == anoBase)
                .Select(r => new AudienciaResponseDto
                {
                    Codigo = r.ControleAta.Codigo.ToString(),
                    AnoBase = r.ControleAta.AnoBase,
                    Fato = r.Fato,
                    DataCadastro = r.DataCadastro,
                    Prazo = r.Prazo,
                    Dias = r.Dias,
                    DataFinal = r.DataFinal,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    Usuario = r.Reclamacao.Usuario.Pessoa.Nome,
                    NomeAcordo = r.Acordos != null ? r.Acordos.NomeAcordo : null,

                    // Listas de Reclamantes / Reclamadas
                    Reclamantes = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),
                    CpfReclamantes = r.Reclamacao.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Cpf ?? "")
                        .ToList(),
                    Reclamadas = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),
                    CnpjReclamadas = r.Reclamacao.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }


        public async Task<QuantidadeAudienciaDto> GetQuantidadeAudienciasAsync(string? anoBase = null)
        {
            // Define o ano a ser filtrado
            int ano = anoBase != null ? int.Parse(anoBase) : DateTime.Now.Year;

            // Conta todos os atendimentos
            var totalGeral = await _context.AtaAudiencia.CountAsync();

            // Conta apenas os do ano desejado com base em DataCadastro
            var totalAnoAtual = await _context.AtaAudiencia
                .Where(a => a.DataCadastro.HasValue && a.DataCadastro.Value.Year == ano)
                .CountAsync();

            return new QuantidadeAudienciaDto
            {
                TotalGeral = totalGeral,
                TotalAnoAtual = totalAnoAtual
            };
        }
        public async Task<List<AudienciaResponseDto>> GetUltimas5AudienciasAsync()
        {
            return await _context.AtaAudiencia
                .Include(a => a.Usuario).ThenInclude(u => u.Pessoa)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(at => at.GrupoReclamantesAtendimento)
                            .ThenInclude(gr => gr.PessoaFisica)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(at => at.GrupoReclamadasAtendimento)
                            .ThenInclude(gr => gr.PessoaJuridica)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(at => at.GrupoRepresentanteAtendimentoFisico)
                            .ThenInclude(rep => rep.PessoaFisica)
                .Include(a => a.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(at => at.GrupoRepresentanteAtendimentoJuridico)
                            .ThenInclude(rep => rep.PessoaJuridica)
                .OrderByDescending(a => a.DataCadastro)
                .Take(5)
                .Select(a => new AudienciaResponseDto
                {
                    IdAta = a.IdAta,
                    DataAudiencia = a.DataCadastro,
                    Codigo = a.ControleAta.Codigo.ToString(),
                    AnoBase = a.ControleAta.AnoBase,


                    grupoReclamantesAtendimento = a.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    grupoReclamadasAtendimento = a.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    //grupoRepresentanteAtendimentoFisico = a.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                     //   .Select(rep => rep.PessoaFisica.Nome)
                    //    .ToList(),

                   // grupoRepresentanteAtendimentoJuridico = a.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                   //     .Select(rep => rep.PessoaJuridica.Nome)
                    //    .ToList()
                })
                .ToListAsync();
        }

        public async Task<List<AudienciaAgrupada>>GetGraficoAudienciaAsync()
        {
            var anoAtual = DateTime.Now.Year;
            // .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // ✅ Filtra pelo ano atual
            return await _context.AtaAudiencia
                .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // garante que não é null
                .GroupBy(r => new
                {
                    Mes = r.DataCadastro.Value.Month,
                    Tipo = r.Acordos.NomeAcordo // ou qualquer propriedade que você esteja usando como "tipo"
                })
                .Select(g => new AudienciaAgrupada
                {
                    Mes = g.Key.Mes,
                    Tipo = g.Key.Tipo.ToString(), // converte para string se não for
                    Quantidade = g.Count()
                })
                .OrderBy(g => g.Mes)
                .ToListAsync();
        }
        public async Task<PagedResult<AudienciaResponseDto>> GetAudienciaCompletoComPaginacaoAsync(
    int pageNumber, int pageSize, string? searchTerm = null)
        {
            // 🔹 Base da query
            var queryBase = _context.AtaAudiencia
                .AsNoTracking()
                .Include(r => r.ControleAta)
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Reclamacao).ThenInclude(rec => rec.ControleReclamacao)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.ControleAtendimento)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimento)
                            .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimentoPJ)
                            .ThenInclude(gr => gr.PessoaPJ)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoReclamadasAtendimento)
                            .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                            .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                            .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.Atendimento)
                        .ThenInclude(a => a.GrupoArtigosAtendimento)
                            .ThenInclude(ga => ga.Artigo)
                .Include(r => r.Acordos)
                .AsQueryable();

            // 🔍 Filtro
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                queryBase = queryBase.Where(r =>
                    // 🔹 Reclamantes PF
                    r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                        .Any(gr => gr.PessoaFisica.Nome.ToLower().Contains(searchTerm) ||
                                   (gr.PessoaFisica.Cpf ?? "").Contains(searchTerm))

                    // 🔹 Reclamantes PJ (fallback)
                    || (!r.Reclamacao.Atendimento.GrupoReclamantesAtendimento.Any()
                        && r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                            .Any(gr => gr.PessoaPJ.Nome.ToLower().Contains(searchTerm)))

                    // 🔹 Reclamadas
                    || r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                        .Any(gr => gr.PessoaJuridica.Nome.ToLower().Contains(searchTerm) ||
                                   (gr.PessoaJuridica.Cnpj ?? "").Contains(searchTerm))

                    // 🔹 Código / Ano
                    || r.ControleAta.Codigo.ToString().Contains(searchTerm)
                    || r.ControleAta.AnoBase.ToString().Contains(searchTerm)
                );
            }

            // 🧾 Ordenação
            var queryOrdenada = queryBase
                .OrderByDescending(r => r.DataCadastro)
                .ThenBy(r => r.ControleAta.Codigo);

            // 📊 Total
            var totalCount = await queryOrdenada.CountAsync();

            // 📄 Paginação + DTO
            var items = await queryOrdenada
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new AudienciaResponseDto
                {
                    IdAta = r.IdAta,
                    IdAtendimento = r.Reclamacao.IdAtendimento,
                    Codigo = r.ControleAta.Codigo.ToString(),
                    AnoBase = r.ControleAta.AnoBase,
                    CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                    AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,
                    Fato = r.Fato,
                    DataFinal = r.DataFinal,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    IdReclamacao = r.IdReclamacao,
                    IdAcordo = r.IdAcordo,
                    NomeAcordo = r.Acordos != null ? r.Acordos.NomeAcordo : null,
                    Prazo = r.Prazo,
                    Dias = r.Dias,
                    DataCadastro = r.DataCadastro,
                    DataAudiencia = r.Reclamacao.DataAudiencia,

                    // =========================
                    // 🔹 RECLAMANTES (PF → PJ)
                    // =========================
                    grupoReclamantesAtendimento =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento.Any()
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Nome).ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Nome).ToList(),

                    grupoReclamantesAtendimentoCpf =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento.Any()
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Cpf).ToList() 
                                : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Cnpj).ToList(),

                    // =========================
                    // 🔹 RECLAMADAS (PJ)
                    // =========================
                    grupoReclamadasAtendimento =
                        r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome).ToList(),

                    grupoReclamadasAtendimentoCnpj =
                        r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // =========================
                    // 🔹 REPRESENTANTES
                    // =========================
                    grupoRepresentanteAtendimentoFisico =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Select(rep => rep.PessoaFisica.Nome).ToList(),

                    grupoRepresentanteAtendimentoFisicoCpf =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Select(rep => rep.PessoaFisica.Cpf ?? "").ToList(),

                    grupoRepresentanteAtendimentoJuridico =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Select(rep => rep.PessoaJuridica.Nome).ToList(),

                    grupoRepresentanteAtendimentoJuridicoCnpj =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Select(rep => rep.PessoaJuridica.Cnpj ?? "").ToList(),

                    // =========================
                    // 🔹 ARTIGOS
                    // =========================
                    grupoArtigos =
                        r.Reclamacao.Atendimento.GrupoArtigosAtendimento
                            .Where(ga => ga.Artigo != null)
                            .Select(ga => ga.Artigo.Titulo)
                            .ToList(),

                    Usuario = r.Reclamacao.Usuario.Pessoa.Nome,
                    Reclamacao = r.Reclamacao.Descricao
                })
                .ToListAsync();

            // ✅ Retorno paginado
            return new PagedResult<AudienciaResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }





    }
}

