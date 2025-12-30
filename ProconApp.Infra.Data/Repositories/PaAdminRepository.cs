using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.PaAdmin;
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
    public class PaAdminRepository : BaseRepository<PaAdmin, Guid>, IPaAdminRepository
    {
        public PaAdminRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<PaAdmin> GetById(Guid idPa)
        {
            return _context.Set<PaAdmin>().Find(idPa);
        }

        public async Task<PaAdmin> GetByNumeroAsync(string paNumero)
        {
            return await _context.PaAdmin
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PaNumero == paNumero);
        }

        public async Task<PaAdmin> GetNumeroAnoProcessoAdministrativoAsync(string paNumero, string ano)
        {
            return await _context.PaAdmin
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PaNumero == paNumero && x.Ano == ano);
        }


        public async Task<PaAdminResponseDto?> GetPaAdminCompletoAsync(Guid idPa)
        {
            var resultado = await _context.PaAdmin
                .AsNoTracking()

                .Include(p => p.Usuario)
                    .ThenInclude(u => u.Pessoa)

                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.ControleReclamacao)

                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(a => a.ControleAtendimento)

                // 🔹 Reclamantes PF
                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimento)
                            .ThenInclude(gr => gr.PessoaFisica)

                // 🔹 Reclamadas PJ
                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(a => a.GrupoReclamadasAtendimento)
                            .ThenInclude(gr => gr.PessoaJuridica)

                // 🔹 Representantes PF
                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                            .ThenInclude(rep => rep.PessoaFisica)

                // 🔹 Representantes PJ
                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                            .ThenInclude(rep => rep.PessoaJuridica)

                // 🔹 Artigos
                .Include(p => p.Reclamacao)
                    .ThenInclude(r => r.Atendimento)
                        .ThenInclude(a => a.GrupoArtigosAtendimento)
                            .ThenInclude(ga => ga.Artigo)

                .Include(p => p.Locais)

                .Where(p => p.IdPa == idPa)

                .Select(p => new PaAdminResponseDto
                {
                    // ===============================
                    // 🔹 DADOS DO PA
                    // ===============================
                    IdPa = p.IdPa,
                    PaNumero = p.PaNumero,
                    Ano = p.Ano,
                    IdReclamacao = p.IdReclamacao,
                    DataCadastro = p.DataCadastro,
                    Status = p.Status,
                    IdUsuario = p.IdUsuario,
                    IdLocais = p.IdLocais,

                    Usuario = p.Usuario != null
                        ? p.Usuario.Pessoa.Nome
                        : null,

                    NomeLocais = p.Locais != null
                        ? p.Locais.NomeLocalizacao
                        : null,

                    // ===============================
                    // 🔹 RECLAMAÇÃO / ATENDIMENTO
                    // ===============================
                    Codigo = p.Reclamacao != null
                        ? p.Reclamacao.ControleReclamacao.Codigo
                        : null,

                    AnoBase = p.Reclamacao != null
                        ? p.Reclamacao.ControleReclamacao.AnoBase
                        : null,

                    CodigoAtendimento = p.Reclamacao != null &&
                                        p.Reclamacao.Atendimento.ControleAtendimento != null
                        ? p.Reclamacao.Atendimento.ControleAtendimento.Codigo
                        : null,

                    AnoBaseAtendimento = p.Reclamacao != null &&
                                         p.Reclamacao.Atendimento.ControleAtendimento != null
                        ? p.Reclamacao.Atendimento.ControleAtendimento.AnoBase
                        : null,

                    UsuarioNomeAtendimento = p.Reclamacao != null &&
                                             p.Reclamacao.Atendimento.Usuario != null
                        ? p.Reclamacao.Atendimento.Usuario.Pessoa.Nome
                        : null,

                    // =================================================
                    // 🔥 RECLAMANTE (PF → fallback PJ)
                    // =================================================
                    GrupoReclamantesAtendimento =
                        p.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                            .Any(gr => gr.PessoaFisica != null)
                            ? p.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Nome)
                                .ToList()
                            : p.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        p.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                            .Any(gr => gr.PessoaFisica != null)
                            ? p.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Cpf ?? "")
                                .ToList()
                            : p.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Cnpj ?? "")
                                .ToList(),
                    GrupoReclamadasAtendimento = p.Reclamacao.Atendimento.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = p.Reclamacao.Atendimento.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // ===============================
                    // 🔹 REPRESENTANTES
                    // ===============================
                    GrupoRepresentanteAtendimentoFisico =
                        p.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
                        p.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Cpf ?? "")
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridica =
                        p.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        p.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Cnpj ?? "")
                            .ToList(),

                    // ===============================
                    // 🔹 ARTIGOS
                    // ===============================
                    GrupoArtigos =
                        p.Reclamacao.Atendimento.GrupoArtigosAtendimento
                            .Where(ga => ga.Artigo != null)
                            .Select(ga => ga.Artigo!.Titulo)
                            .ToList(),

                    UsuarioAtendimento =
                        p.Reclamacao.Atendimento.Usuario.Pessoa.Nome
                })
                .FirstOrDefaultAsync();

            return resultado;
        }



        public async Task<List<PaAdminResponseDto>> GetPaAdminCompletoAsync()
        {
            var resultado = await _context.PaAdmin
                .Include(r => r.Usuario)
                .Include(r => r.Reclamacao)
                    .ThenInclude(re => re.ControleReclamacao)
                .Include(r => r.Locais)
                .Select(r => new PaAdminResponseDto
                {
                    IdPa = r.IdPa,
                    PaNumero = r.PaNumero,
                    Ano = r.Ano,
                    IdReclamacao = r.IdReclamacao,
                    DataCadastro = r.DataCadastro,
                    Status = r.Status,
                    IdUsuario = r.IdUsuario,
                    IdLocais = r.IdLocais,

                    // Dados relacionados:
                    Usuario = r.Usuario != null ? r.Usuario.Pessoa.Nome : null,
                    Codigo = r.Reclamacao != null ? r.Reclamacao.ControleReclamacao.Codigo : null,
                    AnoBase = r.Reclamacao != null ? r.Reclamacao.ControleReclamacao.AnoBase : null,
                    NomeLocais = r.Locais != null ? r.Locais.NomeLocalizacao : null
                })
                .ToListAsync();

            return resultado;
        }

        public async Task<ReclamacaoResponseDto?> GetReclamacaoPa(int codigo, string anoBase)
        {
            var resultado = await _context.Reclamacao
                .AsNoTracking()
                .Include(r => r.ControleReclamacao)
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.ControleAtendimento)

                // 🔹 Reclamantes PF
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)

                // 🔹 Reclamadas PJ
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)

                // 🔹 Representantes PF
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)

                // 🔹 Representantes PJ
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)

                // 🔹 Artigos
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

                    // ===============================
                    // 🔥 RECLAMANTE (PF → fallback PJ)
                    // ===============================
                    GrupoReclamantesAtendimento =
                        r.Atendimento.GrupoReclamantesAtendimento.Any(gr => gr.PessoaFisica != null)
                            ? r.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Nome)
                                .ToList()
                            : r.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Atendimento.GrupoReclamantesAtendimento.Any(gr => gr.PessoaFisica != null)
                            ? r.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Cpf)
                                .ToList()
                            : r.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Cnpj ?? "")
                                .ToList(),
                    GrupoReclamadasAtendimento = r.Atendimento.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = r.Atendimento.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // ===============================
                    // 🔹 REPRESENTANTES
                    // ===============================
                    GrupoRepresentanteAtendimentoFisico =
                        r.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
                        r.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Cpf ?? "")
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridica =
                        r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Cnpj ?? "")
                            .ToList(),

                    // ===============================
                    // 🔹 ARTIGOS
                    // ===============================
                    GrupoArtigos =
                        r.Atendimento.GrupoArtigosAtendimento
                            .Where(ga => ga.Artigo != null)
                            .Select(ga => ga.Artigo!.Titulo)
                            .ToList(),

                    // ===============================
                    // 🔹 USUÁRIOS
                    // ===============================
                    Usuario = r.Usuario.Pessoa.Nome,
                    UsuarioAtendimento = r.Atendimento.Usuario.Pessoa.Nome,

                    // ===============================
                    // 🔹 AUDIÊNCIA
                    // ===============================
                    JaVirouAudiencia =
                        _context.AtaAudiencia.Any(a => a.IdReclamacao == r.IdReclamacao)
                })
                .FirstOrDefaultAsync();

            return resultado;
        }



        public async Task<PaAdmin> ObterRelatorioPaAdminUpdate(Guid idpa)
        {
            return await _context.PaAdmin
                // inclui o usuário e a pessoa relacionada
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                // inclui os locais diretamente do PaAdmin
                .Include(r => r.Locais)
                // inclui a reclamação e o controle dela
                .Include(r => r.Reclamacao)
                    .ThenInclude(rec => rec.ControleReclamacao)
                .FirstOrDefaultAsync(r => r.IdPa == idpa);
        }


        public async Task<List<PaAgrupdado>> ConsultarGraficoBarraPaAsync()
        {
            var anoAtual = DateTime.Now.Year;
            // .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // ✅ Filtra pelo ano atual
            return await _context.PaAdmin
                .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // garante que não é null
                .GroupBy(r => new
                {
                    Mes = r.DataCadastro.Value.Month,
                    //Tipo = r.Finalizar // ou qualquer propriedade que você esteja usando como "tipo"
                })
                .Select(g => new PaAgrupdado
                {
                    Mes = g.Key.Mes,
                   // Tipo = g.Key.Tipo.ToString(), // converte para string se não for
                    Quantidade = g.Count()
                })
                .OrderBy(g => g.Mes)
                .ToListAsync();
        }



    }
}

