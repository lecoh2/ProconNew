using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Notificacao;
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
    public class NotificacaoIntimacaoRepository : BaseRepository<NotificacaoIntimacao, Guid>, INotificaoIntimacaoRepository
    {
        public NotificacaoIntimacaoRepository(SqlServerContext context)
: base(context)
        {
        }
        public async Task<NotificacaoIntimacaoResponseDto?> getRelatorioNotificacao(
      int codigo,
      string anoBase)
        {
            return await _context.NotificacaoIntimacao
                .AsNoTracking()

                .Include(r => r.ControleNotificacao)
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)

                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.ControleReclamacao)

                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.ControleAtendimento)

                // 🔹 Reclamantes PF
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimento)
                            .ThenInclude(gr => gr.PessoaFisica)

                // 🔹 Reclamantes PJ (fallback)
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimentoPJ)
                            .ThenInclude(gr => gr.PessoaPJ)

                // 🔹 Reclamadas PJ
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoReclamadasAtendimento)
                            .ThenInclude(gr => gr.PessoaJuridica)

                // 🔹 Representantes PF
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                            .ThenInclude(rep => rep.PessoaFisica)

                // 🔹 Representantes PJ
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                            .ThenInclude(rep => rep.PessoaJuridica)

                // 🔹 Artigos
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoArtigosAtendimento)
                            .ThenInclude(ga => ga.Artigo)

                .Where(r =>
                    r.ControleNotificacao.Codigo == codigo &&
                    r.ControleNotificacao.AnoBase == anoBase)

                .Select(r => new NotificacaoIntimacaoResponseDto
                {
                    // ===============================
                    // 🔹 DADOS DA NOTIFICAÇÃO
                    // ===============================
                    IdNotificacao = r.IdNotificacao,
                    IdControleNotificacao = r.ControleNotificacao.IdControleNotificacao,
                    IdUsuario = r.IdUsuario,
                    TipoNotificacao = r.TipoNotificacao,
                    Texto = r.Texto,
                    NumeroProcesso = r.NumeroProcesso,
                    DataCadastro = r.DataCadastro,
                    Codigo = r.ControleNotificacao.Codigo,
                    AnoBase = r.ControleNotificacao.AnoBase,

                    CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                    AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,

                    Usuario = r.Usuario.Pessoa.Nome,

                    // ===============================
                    // 🔹 RECLAMAÇÃO
                    // ===============================
                    IdReclamacao = r.Reclamacao.IdReclamacao,
                    IdControleReclamacao = r.Reclamacao.ControleReclamacao.IdControleReclamacao,

                    // =================================================
                    // 🔥 RECLAMANTE (PF → fallback PJ)
                    // =================================================
                    GrupoReclamantesAtendimento =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                            .Any(gr => gr.PessoaFisica != null)
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Nome)
                                .ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                            .Any(gr => gr.PessoaFisica != null)
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Cpf)
                                .ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Cnpj)
                                .ToList(),

                    // ===============================
                    // 🔹 RECLAMADAS PJ
                    // ===============================
                    GrupoReclamadasAtendimento =
                        r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoReclamadasAtendimentoCnpj =
                        r.Reclamacao.Atendimento.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    // ===============================
                    // 🔹 REPRESENTANTES
                    // ===============================
                    GrupoRepresentanteAtendimentoFisico =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Cpf ?? "")
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridica =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Cnpj ?? "")
                            .ToList(),

                    UsuarioAtendimento =
                        r.Reclamacao.Atendimento.Usuario.Pessoa.Nome
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ReclamacaoResponseDto> ConsultarReclamacaoNotificacao(int codigo, string anoBase)
        {
            var resultado = await _context.Reclamacao
     .Where(r => r.ControleReclamacao.Codigo == codigo && r.ControleReclamacao.AnoBase == anoBase)
     .Select(r => new ReclamacaoResponseDto
     {

         IdReclamacao = r.IdReclamacao,
         IdControleReclamacao = r.ControleReclamacao.IdControleReclamacao,
         Codigo = r.ControleReclamacao.Codigo,
         AnoBase = r.ControleReclamacao.AnoBase,
         Descricao = r.Descricao,
         DataAudiencia = r.DataAudiencia,
         Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,

         // Nomes dos Reclamantes
         //Reclamantes = r.GrupoReclamantes
         //    .Select(gr => gr.PessoaFisica.Nome)
         //    .ToList(),

         //// CPFs dos Reclamantes
         //CpfReclamantes = r.GrupoReclamantes
         //    .Select(gr => gr.PessoaFisica.Cpf ?? "")
         //    .ToList(),

         //// Nomes das Reclamadas
         //Reclamadas = r.GrupoReclamadas
         //    .Select(gr => gr.PessoaJuridica.Nome)
         //    .ToList(),

         //// CNPJs das Reclamadas
         //CnpjReclamadas = r.GrupoReclamadas
         //    .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
         //    .ToList(),

         // Nome do Usuário
         Usuario = r.Usuario.Pessoa.Nome
     })
     .FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<NotificacaoIntimacao> GetById(Guid idNotificacao)
        {
            return _context.Set<NotificacaoIntimacao>().Find(idNotificacao);
        }
        public async Task<NotificacaoIntimacao> GetByIdControleReclamacaoNotificacaoIntimacao(Guid idControleReclamacao)
        {
            return await _context.Set<NotificacaoIntimacao>()
        .FirstOrDefaultAsync(r => r.Reclamacao.IdReclamacao == idControleReclamacao);
        }
        public async Task<NotificacaoIntimacaoResponseDto?> GetConsultaNotificaoIntimacaoAsync(
      int codigo,
      string anobase)
        {
            var resultado = await _context.NotificacaoIntimacao
                .AsNoTracking()

                .Include(r => r.ControleNotificacao)

                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)

                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.ControleReclamacao)

                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.ControleAtendimento)

                // 🔹 Reclamantes PF
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoReclamantesAtendimento)
                            .ThenInclude(gr => gr.PessoaFisica)

                // 🔹 Reclamadas PJ
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoReclamadasAtendimento)
                            .ThenInclude(gr => gr.PessoaJuridica)

                // 🔹 Representantes PF
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                            .ThenInclude(rep => rep.PessoaFisica)

                // 🔹 Representantes PJ
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                            .ThenInclude(rep => rep.PessoaJuridica)

                // 🔹 Artigos
                .Include(r => r.Reclamacao)
                    .ThenInclude(rc => rc.Atendimento)
                        .ThenInclude(a => a.GrupoArtigosAtendimento)
                            .ThenInclude(ga => ga.Artigo)

                .Where(r =>
                    r.ControleNotificacao.Codigo == codigo &&
                    r.ControleNotificacao.AnoBase == anobase)

                .Select(r => new NotificacaoIntimacaoResponseDto
                {
                    // ===============================
                    // 🔹 DADOS DA NOTIFICAÇÃO
                    // ===============================
                    IdNotificacao = r.IdNotificacao,
                    IdControleNotificacao = r.ControleNotificacao.IdControleNotificacao,

                    IdUsuario = r.IdUsuario,
                    TipoNotificacao = r.TipoNotificacao,
                    Texto = r.Texto,
                    NumeroProcesso = r.NumeroProcesso,
                    DataCadastro = r.DataCadastro,
                    Codigo = r.ControleNotificacao.Codigo,
                    AnoBase = r.ControleNotificacao.AnoBase,
                    CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                    AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,
                    Usuario = r.Usuario.Pessoa.Nome,

                    // ===============================
                    // 🔹 RECLAMAÇÃO
                    // ===============================
                    IdReclamacao = r.Reclamacao.IdReclamacao,
                    IdControleReclamacao = r.Reclamacao.ControleReclamacao.IdControleReclamacao,

                    // =================================================
                    // 🔥 RECLAMANTE (PF → fallback PJ)
                    // =================================================
                    GrupoReclamantesAtendimento =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                            .Any(gr => gr.PessoaFisica != null)
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Nome)
                                .ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                            .Any(gr => gr.PessoaFisica != null)
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Where(gr => gr.PessoaFisica != null)
                                .Select(gr => gr.PessoaFisica!.Cpf)
                                .ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Where(gr => gr.PessoaPJ != null)
                                .Select(gr => gr.PessoaPJ!.Cnpj)
                                .ToList(),
                    GrupoReclamadasAtendimento = r.Reclamacao.Atendimento.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = r.Reclamacao.Atendimento.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // ===============================
                    // 🔹 REPRESENTANTES
                    // ===============================
                    GrupoRepresentanteAtendimentoFisico =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Where(rep => rep.PessoaFisica != null)
                            .Select(rep => rep.PessoaFisica!.Cpf ?? "")
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridica =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Where(rep => rep.PessoaJuridica != null)
                            .Select(rep => rep.PessoaJuridica!.Cnpj ?? "")
                            .ToList(),

                    UsuarioAtendimento =
                        r.Reclamacao.Atendimento.Usuario.Pessoa.Nome
                })
                .FirstOrDefaultAsync();

            return resultado;
        }
        public async Task<NotificacaoIntimacao> NotificacaoExist(Guid idRedlamacao)
        {
            return await _context.Set<NotificacaoIntimacao>()
                .FirstOrDefaultAsync(a => a.IdReclamacao == idRedlamacao);
        }

        public async Task<NotificacaoIntimacaoResponseDto?> GetConsultaNotificaoIntimacaoAsync(Guid id)
        {
            return await _context.NotificacaoIntimacao
                .AsNoTracking()
                .Where(r => r.IdControleNotificacao == id)
                .Select(r => new NotificacaoIntimacaoResponseDto
                {
                    IdNotificacao = r.IdNotificacao,
                    IdControleNotificacao = r.ControleNotificacao.IdControleNotificacao,
                    IdUsuario = r.IdUsuario,
                    TipoNotificacao = r.TipoNotificacao,
                    IdControleReclamacao = r.Reclamacao.ControleReclamacao.IdControleReclamacao,
                    Codigo = r.ControleNotificacao.Codigo,
                    AnoBase = r.ControleNotificacao.AnoBase,
                    Texto = r.Texto,
                    NumeroProcesso = r.NumeroProcesso,
                    AnoProcesso = r.AnoProcesso,
                    Usuario = r.Usuario.Pessoa.Nome,
                    IdReclamacao = r.Reclamacao.IdReclamacao,
                    DataCadastro = r.DataCadastro,

                    CodigoAtendimento = r.Reclamacao.Atendimento.ControleAtendimento.Codigo,
                    AnoBaseAtendimento = r.Reclamacao.Atendimento.ControleAtendimento.AnoBase,

                    CodigoReclamacao = r.Reclamacao.ControleReclamacao.Codigo,
                    AnoBaseReclamacao = r.Reclamacao.ControleReclamacao.AnoBase,

                    // =========================================
                    // RECLAMANTES (PF -> fallback PJ)
                    // =========================================
                    GrupoReclamantesAtendimento =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento.Any()
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Nome)
                                .ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Reclamacao.Atendimento.GrupoReclamantesAtendimento.Any()
                            ? r.Reclamacao.Atendimento.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Cpf)
                                .ToList()
                            : r.Reclamacao.Atendimento.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Cnpj)
                                .ToList(),

                    // =========================================
                    // REPRESENTANTES PF
                    // =========================================
                    GrupoRepresentanteAtendimentoFisico =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Select(rep => rep.PessoaFisica.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoFisico
                            .Select(rep => rep.PessoaFisica.Cpf ?? "")
                            .ToList(),

                    // =========================================
                    // REPRESENTANTES PJ
                    // =========================================
                    GrupoRepresentanteAtendimentoJuridica =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Select(rep => rep.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        r.Reclamacao.Atendimento.GrupoRepresentanteAtendimentoJuridico
                            .Select(rep => rep.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    UsuarioNomeAtendimento =
                        r.Reclamacao.Atendimento.Usuario.Pessoa.Nome
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<NotificacaoIntimacaoResponseDto>> GetConsultaNotificaoIntimacaoAsync()
        {
            var resultado = await _context.NotificacaoIntimacao

         .Select(r => new NotificacaoIntimacaoResponseDto
         {
             IdNotificacao = r.IdNotificacao,
             IdControleNotificacao = r.ControleNotificacao.IdControleNotificacao,
             IdUsuario = r.IdUsuario,
             TipoNotificacao = r.TipoNotificacao,
             IdControleReclamacao = r.Reclamacao.ControleReclamacao.IdControleReclamacao,
             Codigo = r.ControleNotificacao.Codigo,
             AnoBase = r.ControleNotificacao.AnoBase,
             Texto = r.Texto,
             NumeroProcesso = r.NumeroProcesso,
             AnoProcesso = r.AnoProcesso,
             Usuario = r.Usuario.Pessoa.Nome,
             IdReclamacao = r.IdReclamacao,
             DataCadastro = r.DataCadastro
         })
         .ToListAsync();

            return resultado;

        }

        public Task<List<NotificacaoIntimacaoResponseDto>> GetNotificacaoCompletaAsync()
        {
            throw new NotImplementedException();
        }

        public Task<NotificacaoIntimacao> GetNotificacaoIntimacaoComGrupoReclamacadasAsync(Guid idNotificacao)
        {
            throw new NotImplementedException();
        }

        public async Task<NotificacaoIntimacaoResponseDto> GetNotificacaoIntimacaoComGrupoReclamantesAsync(Guid idNotificacao)
        {
            var resultado = await _context.NotificacaoIntimacao
           .Where(r => r.IdNotificacao == idNotificacao)
           .Select(r => new NotificacaoIntimacaoResponseDto
           {
               Codigo = r.ControleNotificacao.Codigo,
               AnoBase = r.ControleNotificacao.AnoBase,
               IdNotificacao = r.IdNotificacao,
               Texto = r.Texto,
               NumeroProcesso = r.NumeroProcesso,
               // Nome do Usuário
               Usuario = r.Usuario.Pessoa.Nome
           })
           .FirstOrDefaultAsync();

            return resultado;

        }

        public async Task<NotificacaoIntimacao> GetNumeroAnoProcessoAdministrativoAsync(string numeroProcesso, string anoProcesso)
        {
            return await _context.NotificacaoIntimacao
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.NumeroProcesso == numeroProcesso && x.AnoProcesso == anoProcesso);
        }
        public Task<List<NotificacaoIntimacao>> GetNotificacaoIntimacaoEntreDatasAsync(DateTime inicio, DateTime fim)
        {
            throw new NotImplementedException();
        }

        public Task<NotificacaoIntimacaoResponseDto> GetReclamacaoConsultaEditcaoAsync(int codico, string anoBase)
        {
            throw new NotImplementedException();
        }

        public Task<NotificacaoIntimacaoResponseDto> ObterRelatorioNotificacao(int codigo, string anoBase)
        {
            throw new NotImplementedException();
        }

        public Task<NotificacaoIntimacaoUpdateRequestDto> ObterRelatorioNotificacaoIntimacaoUpdate(Guid idNotificacao)
        {
            throw new NotImplementedException();
        }


        public async Task<NotificacaoIntimacao> ObterRelatorioNotificacaoUpdate(Guid idNotificacao)
        {
            return await _context.NotificacaoIntimacao
                // inclui o usuário e a pessoa relacionada
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                // inclui os locais diretamente do PaAdmin
                .Include(r => r.ControleNotificacao)
                // inclui a reclamação e o controle dela
                .Include(r => r.Reclamacao)

                .FirstOrDefaultAsync(r => r.IdNotificacao == idNotificacao);
        }

        public async Task<List<NotificacaoAgrupada>> ConsultarGraficoNotificacaoAsync()
        {
            var anoAtual = DateTime.Now.Year;
            // .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // ✅ Filtra pelo ano atual
            return await _context.NotificacaoIntimacao
                .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // garante que não é null
                .GroupBy(r => new
                {
                    Mes = r.DataCadastro.Value.Month,
                    Tipo = r.TipoNotificacao // ou qualquer propriedade que você esteja usando como "tipo"
                })
                .Select(g => new NotificacaoAgrupada
                {
                    Mes = g.Key.Mes,
                    Tipo = g.Key.Tipo.ToString(), // converte para string se não for
                    Quantidade = g.Count()
                })
                .OrderBy(g => g.Mes)
                .ToListAsync();
        }

    }
}


