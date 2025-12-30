using Bogus;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProconApp.Infra.Data.Repositories
{
    public class ReclamacaoRepository : BaseRepository<Reclamacao, Guid>, IReclamacaoRepository
    {
        public ReclamacaoRepository(SqlServerContext context) : base(context)
        {
        }
        public async Task<List<Reclamacao>> GetReclamacoesEntreDatasAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Reclamacao
                .Where(r => r.DataAudiencia != null &&
                            r.DataAudiencia >= inicio &&
                            r.DataAudiencia <= fim)
                .ToListAsync();
        }

        public async Task<Reclamacao> GetById(Guid idReclamacao)
        {
            return _context.Set<Reclamacao>().Find(idReclamacao);
        }
        public async Task<Reclamacao> GetByIdControleReclamacao(Guid idReclamacao)
        {
            return await _context.Set<Reclamacao>()
        .FirstOrDefaultAsync(r => r.IdReclamacao == idReclamacao);
        }
        public async Task<Reclamacao> GetByIdControleReclamacaoNotificacao(Guid idControleReclamacao)
        {
            return await _context.Set<Reclamacao>()
        .FirstOrDefaultAsync(r => r.IdControleReclamacao == idControleReclamacao);
        }
        public async Task<Reclamacao> GetReclamacaoComGrupoReclamacadasAsync(Guid idReclamacao)
        {

            var reclamacao = await _context.Set<Reclamacao>()
         .Include(r => r.GrupoReclamadasAtendimento)  // Inclui o grupo de reclamadas
         .ThenInclude(gr => gr.PessoaJuridica)  // Inclui os detalhes da reclamda (caso haja)
         .FirstOrDefaultAsync(r => r.IdReclamacao == idReclamacao);

            return reclamacao;
        }
        public async Task<ReclamacaoResponseDto> GetReclamacaoComGrupoReclamantesAsync(Guid idReclamacao)
        {
            var resultado = await _context.Reclamacao
          .Where(r => r.IdReclamacao == idReclamacao)
          .Select(r => new ReclamacaoResponseDto
          {
              Codigo = r.ControleReclamacao.Codigo,
              AnoBase = r.ControleReclamacao.AnoBase,
              IdReclamacao = r.IdReclamacao,
              Descricao = r.Descricao,
              DataAudiencia = r.DataAudiencia,
              Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
              
              Usuario = r.Usuario.Pessoa.Nome
          })
          .FirstOrDefaultAsync();

            return resultado;

        }
        //public async Task<List<ReclamacaoResponseDto>> GetReclamacaoCompletaAsync()
        //{
        //    var resultado = await _context.Reclamacao
        //        .OrderBy(r => Convert.ToInt32(r.ControleReclamacao.Codigo))
        //        .ThenBy(r => r.ControleReclamacao.AnoBase)
        //        .Select(r => new ReclamacaoResponseDto
        //        {
        //            Codigo = r.ControleReclamacao.Codigo.ToString(),
        //            AnoBase = r.ControleReclamacao.AnoBase,
        //            IdReclamacao = r.IdReclamacao,
        //            Descricao = r.Descricao,
        //            DataAudiencia = r.DataAudiencia,
        //            DataReclamacao = r.DataReclamacao,
        //            Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
        //            Reclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Nome).ToList(),
        //            CpfReclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
        //            Reclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Nome).ToList(),
        //            CnpjReclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),
        //            Usuario = r.Usuario.Pessoa.Nome,

        //            // 👇 Inclui representantes (nome e CNPJ)
        //            Representantes = r.Representantes.Select(rep => rep.PessoaFisica.Nome).ToList(),
        //            CnpjRepresentantes = r.Representantes.Select(rep => rep.PessoaFisica.Cpf ?? "").ToList()
        //        })
        //        .ToListAsync();

        //    return resultado;
        //}

        //CONSULTAR RECLAMAÇÃO COMPLETa sem paginação
        public async Task<List<ReclamacaoResponseDto>> GetReclamacaoCompletaAsync()
        {
            var reclamacoes = await _context.Reclamacao
                .Include(r => r.ControleReclamacao)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                //.Include(r => r.Atendimento)
                //    .ThenInclude(a => a.GrupoRepresentanteAtendimentoFisico)
                //        .ThenInclude(rep => rep.PessoaFisica)
                //.Include(r => r.Atendimento)
                //    .ThenInclude(a => a.GrupoRepresentanteAtendimentoJuridico)
                //        .ThenInclude(rep => rep.PessoaJuridica)
                //.Include(r => r.Atendimento)
                //    .ThenInclude(a => a.GrupoArtigosAtendimento)
                //        .ThenInclude(ga => ga.Artigo)
                //.Include(r => r.Usuario)
                    //.ThenInclude(u => u.Pessoa)
                .OrderBy(r => Convert.ToInt32(r.ControleReclamacao.Codigo ?? 0))
                .ThenBy(r => r.ControleReclamacao.AnoBase ?? "")
                .ToListAsync();

            var resultado = reclamacoes.Select(r => new ReclamacaoResponseDto
            {
                Codigo = r.ControleReclamacao?.Codigo,
                AnoBase = r.ControleReclamacao?.AnoBase,
                IdReclamacao = r.IdReclamacao,
                IdAtendimento = r.IdAtendimento,
                Descricao = r.Descricao,
                DataAudiencia = r.DataAudiencia,
                DataReclamacao = r.DataReclamacao,
                Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,

                // Reclamantes
                GrupoReclamantesAtendimento = r.Atendimento?.GrupoReclamantesAtendimento?.Select(gr => gr.PessoaFisica?.Nome ?? "").ToList() ?? new List<string>(),
                GrupoReclamantesAtendimentoCpf = r.Atendimento?.GrupoReclamantesAtendimento?.Select(gr => gr.PessoaFisica?.Cpf ?? "").ToList() ?? new List<string>(),

                // Representantes Físicos
                //GrupoRepresentanteAtendimentoFisico = r.Atendimento?.GrupoRepresentanteAtendimentoFisico?.Select(rep => rep.PessoaFisica?.Nome ?? "").ToList() ?? new List<string>(),
                //GrupoRepresentanteAtendimentoFisicoCpf = r.Atendimento?.GrupoRepresentanteAtendimentoFisico?.Select(rep => rep.PessoaFisica?.Cpf ?? "").ToList() ?? new List<string>(),

                // Reclamadas
                GrupoReclamadasAtendimento = r.Atendimento?.GrupoReclamadasAtendimento?.Select(gr => gr.PessoaJuridica?.Nome ?? "").ToList() ?? new List<string>(),
                GrupoReclamadasAtendimentoCnpj = r.Atendimento?.GrupoReclamadasAtendimento?.Select(gr => gr.PessoaJuridica?.Cnpj ?? "").ToList() ?? new List<string>(),

                // Representantes Jurídicos
                //GrupoRepresentanteAtendimentoJuridica = r.Atendimento?.GrupoRepresentanteAtendimentoJuridico?.Select(rep => rep.PessoaJuridica?.Nome ?? "").ToList() ?? new List<string>(),
                //GrupoRepresentanteAtendimentoJuridicaCnpj = r.Atendimento?.GrupoRepresentanteAtendimentoJuridico?.Select(rep => rep.PessoaJuridica?.Cnpj ?? "").ToList() ?? new List<string>(),

                // Artigos
                //GrupoArtigos = r.Atendimento?.GrupoArtigosAtendimento?.Where(ga => ga.Artigo != null).Select(ga => ga.Artigo?.Titulo ?? "").Distinct().ToList() ?? new List<string>(),

                // Usuário
                Usuario = r.Usuario?.Pessoa?.Nome ?? "",

                // Flag
                JaVirouAudiencia = _context.AtaAudiencia.Any(a => a.IdReclamacao == r.IdReclamacao)
            }).ToList();

            return resultado;
        }
        //public async Task<PagedResult<ReclamacaoResponseDto>> GetReclamacaoCompletaComPaginacaoAsync(int pageNumber, int pageSize)
        //{
        //    if (pageNumber <= 0) pageNumber = 1;
        //    if (pageSize <= 0) pageSize = 10;

        //    var queryBase = _context.Reclamacao
        //        .OrderBy(r => r.ControleReclamacao.Codigo)
        //        .ThenBy(r => r.ControleReclamacao.AnoBase);

        //    var totalCount = await queryBase.CountAsync();

        //    var queryPaginada = queryBase
        //        .Skip((pageNumber - 1) * pageSize)
        //        .Take(pageSize)
        //        .Select(r => new ReclamacaoResponseDto
        //        {
        //            Codigo = r.ControleReclamacao.Codigo.HasValue ? r.ControleReclamacao.Codigo.Value : 0,
        //            AnoBase = r.ControleReclamacao.AnoBase,
        //            IdReclamacao = r.IdReclamacao,
        //            Descricao = r.Descricao,
        //            DataAudiencia = r.DataAudiencia,
        //            DataReclamacao = r.DataReclamacao,
        //            Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
        //            //Reclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Nome).ToList(),
        //            //CpfReclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
        //            //Reclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Nome).ToList(),
        //            //CnpjReclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),
        //            Usuario = r.Usuario.Pessoa.Nome,
        //            JaVirouAudiencia = _context.AtaAudiencia.Any(a => a.IdReclamacao == r.IdReclamacao)
        //        });

        //    var items = await queryPaginada.ToListAsync();

        //    return new PagedResult<ReclamacaoResponseDto>
        //    {
        //        Items = items,
        //        TotalCount = totalCount,
        //        PageNumber = pageNumber,
        //        PageSize = pageSize
        //    };
        //}

        public async Task<PagedResult<ReclamacaoResponseDto>>
     GetReclamacaoCompletoComPaginacaoAsync(
         int pageNumber,
         int pageSize,
         string? searchTerm = null)
        {
            // 1️⃣ Base da query
            var queryBase = _context.Reclamacao
                .AsNoTracking()
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(r => r.ControleReclamacao)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(a => a.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .AsQueryable();

            // 2️⃣ Filtro (PF -> PJ)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                queryBase = queryBase.Where(r =>
                    // 🔹 Reclamante PF
                    r.Atendimento.GrupoReclamantesAtendimento
                        .Any(gr =>
                            gr.PessoaFisica.Nome.ToLower().Contains(searchTerm) ||
                            gr.PessoaFisica.Cpf.ToLower().Contains(searchTerm))

                    // 🔹 Reclamante PJ (fallback)
                    || r.Atendimento.GrupoReclamadasAtendimento
                        .Any(gr =>
                            gr.PessoaJuridica.Nome.ToLower().Contains(searchTerm) ||
                            gr.PessoaJuridica.Cnpj.ToLower().Contains(searchTerm))

                    // 🔹 Código / Ano
                    || r.ControleReclamacao.Codigo.ToString().Contains(searchTerm)
                    || r.ControleReclamacao.AnoBase.Contains(searchTerm)
                );
            }

            // 3️⃣ Ordenação
            var queryOrdenada = queryBase
                .OrderBy(r => r.ControleReclamacao.Codigo)
                .ThenBy(r => r.ControleReclamacao.AnoBase);

            // 4️⃣ Total
            var totalCount = await queryOrdenada.CountAsync();

            // 5️⃣ Paginação + DTO
            var items = await queryOrdenada
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReclamacaoResponseDto
                {
                    IdReclamacao = r.IdReclamacao,
                    Codigo = r.ControleReclamacao.Codigo,
                    AnoBase = r.ControleReclamacao.AnoBase,
                    DataReclamacao = r.DataReclamacao,
                    DataAudiencia = r.DataAudiencia,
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
                    // 🔹 USUÁRIO
                    // =========================

                    Usuario = r.Usuario.Pessoa.Nome
                })
                .ToListAsync();

            // 6️⃣ Retorno paginado
            return new PagedResult<ReclamacaoResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }



        public async Task<ReclamacaoResponseDto> GetReclamacaoCompletaAsync(Guid id)
        {
            var resultado = await _context.Reclamacao
                .Where(r => r.IdReclamacao == id)
                .OrderBy(r => Convert.ToInt32(r.ControleReclamacao.Codigo))
                .ThenBy(r => r.ControleReclamacao.AnoBase)
                .Select(r => new ReclamacaoResponseDto
                {
                    Codigo = r.ControleReclamacao.Codigo,
                    AnoBase = r.ControleReclamacao.AnoBase,
                    IdReclamacao = r.IdReclamacao,
                    IdAtendimento = r.IdAtendimento,
                    IdControleReclamacao = r.IdControleReclamacao,
                    Descricao = r.Descricao,
                    DataAudiencia = r.DataAudiencia,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    DataReclamacao=r.DataReclamacao,

                    //ReclamantesSimples = r.GrupoReclamantes.Select(gr => new PessoaSimplesDto
                    //{
                    //    Id = gr.PessoaFisica.IdPessoa ?? Guid.Empty,
                    //    Nome = gr.PessoaFisica.Nome
                    //}).ToList(),

                    //Reclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Nome).ToList(),

                    //CpfReclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),

                    //ReclamadasSimples = r.GrupoReclamadas.Select(gr => new PessoaSimplesDto
                    //{
                    //    Id = gr.PessoaJuridica.IdPessoa ?? Guid.Empty,
                    //    Nome = gr.PessoaJuridica.Nome
                    //}).ToList(),

                    //Reclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Nome).ToList(),

                    //CnpjReclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    Usuario = r.Usuario.Pessoa.Nome
                })
              .FirstOrDefaultAsync();

            return resultado;
        }
        public async Task<ICollection<Reclamacao>> GetReclamacaoComRelacionamentosAsync()
        {
            throw new NotImplementedException();
        }
        public async Task<ReclamacaoResponseDto> ObterRelatorioReclamacao(int codigo, string anoBase)
        {
            return await _context.Reclamacao
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.ControleReclamacao)
                .Where(r => r.ControleReclamacao.Codigo == codigo && r.ControleReclamacao.AnoBase == anoBase)
                .Select(r => new ReclamacaoResponseDto
                {
                    Codigo = r.ControleReclamacao.Codigo,
                    AnoBase = r.ControleReclamacao.AnoBase,
                    Descricao = r.Descricao,
                    DataAudiencia = r.DataAudiencia,
                    Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
                    Usuario = r.Usuario.Pessoa.Nome,

                    // Listas de Reclamantes / Reclamadas
                    GrupoReclamantesAtendimento = r.Atendimento.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    GrupoReclamadasAtendimento = r.Atendimento.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    // Se quiser incluir representantes também:
                    GrupoRepresentanteAtendimentoFisico = r.Atendimento.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome)
                        .ToList(),

                    GrupoRepresentanteAtendimentoJuridica = r.Atendimento.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Reclamacao> ObterReclamacaoCompleta(Guid idReclamacao)
        {
            return await _context.Reclamacao
                .Include(r => r.GrupoReclamadasAtendimento)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoReclamantesAtendimento)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoFisico)
                    .ThenInclude(rep => rep.PessoaFisica)
                       .Include(r => r.GrupoRepresentanteAtendimentoJuridico)
                    .ThenInclude(rep => rep.PessoaJuridica)
                .FirstOrDefaultAsync(r => r.IdReclamacao == idReclamacao);
        }
        public async Task<ReclamacaoResponseDto> GetReclamacaoConsultaEditcaoAsync(int codigo, string anoBase)
        {

            var resultado = await _context.Reclamacao
          .Where(r => r.ControleReclamacao.Codigo == codigo && r.ControleReclamacao.AnoBase == anoBase)
          .Select(r => new ReclamacaoResponseDto
          {
              IdReclamacao = r.IdReclamacao,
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
        public async Task<Reclamacao> ObterRelatorioReclamacaoUpdate(Guid idReclamacao)
        {
            return await _context.Reclamacao
                 .Include(r => r.ControleReclamacao)
                .Include(r => r.GrupoReclamadasAtendimento)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoReclamantesAtendimento)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoFisico)
                    .ThenInclude(rp => rp.PessoaFisica)
                      .Include(r => r.GrupoRepresentanteAtendimentoJuridico)
                    .ThenInclude(rp => rp.PessoaJuridica)
                .FirstOrDefaultAsync(r => r.IdReclamacao == idReclamacao);
        }

        public async Task<Reclamacao> AtendimentoExist(Guid idAtendimento)
        {
            return await _context.Set<Reclamacao>()
                .FirstOrDefaultAsync(a => a.IdAtendimento == idAtendimento);
        }

        public async Task<QuantidadeReclamacaoDto> GetQuantidadeReclamacaoAsync(string? anoBase = null)
        {
            // Define o ano a ser filtrado
            int ano = anoBase != null ? int.Parse(anoBase) : DateTime.Now.Year;

            // Conta todos os atendimentos
            var totalGeral = await _context.Reclamacao.CountAsync();

            // Conta apenas os do ano desejado com base em DataCadastro
            var totalAnoAtual = await _context.Reclamacao
                .Where(a => a.DataReclamacao.HasValue && a.DataReclamacao.Value.Year == ano)
                .CountAsync();

            return new QuantidadeReclamacaoDto
            {
                TotalGeral = totalGeral,
                TotalAnoAtual = totalAnoAtual
            };
        }

        public async Task<List<ReclamacaoAgrupada>> ConsultarGraficoBarraReclamacaoAsync()
        {
            var anoAtual = DateTime.Now.Year;
            // .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual) // ✅ Filtra pelo ano atual
            return await _context.Reclamacao
                .Where(r => r.DataReclamacao.HasValue && r.DataReclamacao.Value.Year == anoAtual) // garante que não é null
                .GroupBy(r => new
                {
                    Mes = r.DataReclamacao.Value.Month,
                    Tipo = r.Finalizar // ou qualquer propriedade que você esteja usando como "tipo"
                })
                .Select(g => new ReclamacaoAgrupada
                {
                    Mes = g.Key.Mes,
                    Tipo = g.Key.Tipo.ToString(), // converte para string se não for
                    Quantidade = g.Count()
                })
                .OrderBy(g => g.Mes)
                .ToListAsync();
        }

        public async Task<List<ReclamacaoResponseDto>> GetUltimas5ReclamacoesAsync()
        {
            return await _context.Reclamacao
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoReclamantesAtendimento)
                        .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoReclamadasAtendimento)
                        .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoRepresentanteAtendimentoFisico)
                        .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.Atendimento)
                    .ThenInclude(at => at.GrupoRepresentanteAtendimentoJuridico)
                        .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.ControleReclamacao)
                .OrderByDescending(r => r.DataReclamacao)
                .Take(7)
                .Select(r => new ReclamacaoResponseDto
                {
                    IdReclamacao = r.IdReclamacao,
                    DataReclamacao = r.DataReclamacao,
                    Codigo = r.ControleReclamacao.Codigo,
                    AnoBase = r.ControleReclamacao.AnoBase,

                    GrupoReclamantesAtendimento = r.Atendimento.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    GrupoReclamadasAtendimento = r.Atendimento.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),
                })
                .ToListAsync();
        }


    }
}

