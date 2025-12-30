using Bogus;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.GrupoArtigoAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamandasAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoRepresentanteAtendimentoJuridico;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    public class AtendimentoRepository : BaseRepository<Atendimento, Guid>, IAtendimentoRepository
    {
        public AtendimentoRepository(SqlServerContext context) : base(context)
        {
        }

        public async Task<Atendimento> GetAtendimentoComGrupoReclamacadasAsync(Guid idAtendimento)
        {
            throw new NotImplementedException();
        }
        public async Task<List<AtendimentoResponseDto>> GetAtendimentoCompletaAsync()
        {
            var resultado = await _context.Atendimento
                .OrderBy(r => Convert.ToInt32(r.ControleAtendimento.Codigo))
                .ThenBy(r => r.ControleAtendimento.AnoBase)
                .Select(r => new AtendimentoResponseDto
                {
                    Codigo = r.ControleAtendimento.Codigo.ToString(),
                    AnoBase = r.ControleAtendimento.AnoBase,
                    IdAtendimento = r.IdAtendimento,
                    Fato = r.Fato,
                    DataCadastro = r.DataCadastro,

                    GrupoReclamantesAtendimento = r.GrupoReclamantesAtendimento
                                   .Select(gr => gr.PessoaFisica.Nome).ToList(),
                    GrupoReclamantesAtendimentoCpf = r.GrupoReclamantesAtendimento
                                      .Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
                    GrupoReclamadasAtendimento = r.GrupoReclamadasAtendimento
                                  .Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = r.GrupoReclamadasAtendimento
                                       .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),
                    //GrupoRepresentanteAtendimentoFisico = r.GrupoRepresentanteAtendimentoFisico
                    //                       .Select(gr => gr.PessoaFisica.Nome).ToList(),
                    //GrupoRepresentanteAtendimentoFisicoCpf = r.GrupoRepresentanteAtendimentoFisico
                    //                          .Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
                    //GrupoRepresentanteAtendimentoJuridica = r.GrupoRepresentanteAtendimentoJuridico
                    //                         .Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    //GrupoRepresentanteAtendimentoJuridicaCnpj = r.GrupoRepresentanteAtendimentoJuridico
                    //                             .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // Aqui o correto:
                    //Artigos = r.GrupoArtigosAtendimento
                    //           .Select(gaa => gaa.Artigo.Titulo)
                    //           .ToList(),

                    Usuario = r.Usuario.Pessoa.Nome
                })
                .ToListAsync();

            return resultado;
        }
        public async Task<int> GetQtdAtendimentoAsync()
        {
            return await _context.Atendimento.CountAsync();
        }
        public async Task<int> GetQuantidadeAtendimentosAnoAtualAsync(string anoBase)
        {
            return await _context.Atendimento
                .Where(a => a.ControleAtendimento.AnoBase == anoBase)
                .CountAsync();
        }
        public async Task<QuantidadeAtendimentosDto> GetQuantidadeAtendimentosAsync(string? anoBase = null)
        {
            // Define o ano a ser filtrado
            int ano = anoBase != null ? int.Parse(anoBase) : DateTime.Now.Year;

            // Conta todos os atendimentos
            var totalGeral = await _context.Atendimento.CountAsync();

            // Conta apenas os do ano desejado com base em DataCadastro
            var totalAnoAtual = await _context.Atendimento
                .Where(a => a.DataCadastro.HasValue && a.DataCadastro.Value.Year == ano)
                .CountAsync();

            return new QuantidadeAtendimentosDto
            {
                TotalGeral = totalGeral,
                TotalAnoAtual = totalAnoAtual
            };
        }

        public async Task<AtendimentoResponseDto> GetAtendimentoComGrupoReclamantesAsync(Guid idAtendimento)
        {
            var result = await _context.Atendimento
            .Where(r => r.IdAtendimento == idAtendimento)
            .Select(r => new AtendimentoResponseDto
            {
                Codigo = r.ControleAtendimento.Codigo.ToString(),
                AnoBase = r.ControleAtendimento.AnoBase,
                IdAtendimento = r.IdAtendimento,
                Fato = r.Fato,
                DataCadastro = r.DataCadastro,
                //Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,

                // Nomes dos Reclamantes
                GrupoReclamantesAtendimento = r.GrupoReclamantesAtendimento
                    .Select(gr => gr.PessoaFisica.Nome)
                    .ToList(),

                // CPFs dos Reclamantes
                GrupoReclamantesAtendimentoCpf = r.GrupoReclamantesAtendimento
                    .Select(gr => gr.PessoaFisica.Cpf ?? "")
                    .ToList(),

                // Nomes das Reclamadas
                GrupoReclamadasAtendimento = r.GrupoReclamadasAtendimento
                    .Select(gr => gr.PessoaJuridica.Nome)
                    .ToList(),

                // CNPJs das Reclamadas
                GrupoReclamadasAtendimentoCnpj = r.GrupoReclamadasAtendimento
                    .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                    .ToList(),

                // Nome do Usuário

            })
            .FirstOrDefaultAsync();

            return result;
        }
        //public async Task<PagedResult<AtendimentoResponseDto>> GetAtendimentoCompletoComPaginacaoAsync(int pageNumber, int pageSize)
        //{
        //    if (pageNumber <= 0) pageNumber = 1;
        //    if (pageSize <= 0) pageSize = 10;

        //    var queryBase = _context.Atendimento
        //        .OrderBy(r => r.ControleAtendimento.Codigo)
        //        .ThenBy(r => r.ControleAtendimento.AnoBase);

        //    var totalCount = await queryBase.CountAsync();

        //    var queryPaginada = queryBase
        //        .Skip((pageNumber - 1) * pageSize)
        //        .Take(pageSize)
        //        .Select(r => new AtendimentoResponseDto
        //        {
        //            IdAtendimento = r.IdAtendimento,
        //            Codigo = r.ControleAtendimento.Codigo.HasValue ? r.ControleAtendimento.Codigo.Value.ToString() : null,
        //            AnoBase = r.ControleAtendimento.AnoBase,
        //            Fato = r.Fato,
        //            DataCadastro = r.DataCadastro,

        //            // Reclamantes
        //            GrupoReclamantesAtendimento = r.GrupoReclamantesAtendimento.Select(gr => gr.PessoaFisica.Nome).ToList(),
        //            GrupoReclamantesAtendimentoCpf = r.GrupoReclamantesAtendimento.Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),

        //            // Reclamadas
        //            GrupoReclamadasAtendimento = r.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Nome).ToList(),
        //            GrupoReclamadasAtendimentoCnpj = r.GrupoReclamadasAtendimento.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),
        //            Usuario = r.Usuario.Pessoa.Nome,

        //        });

        //    var items = await queryPaginada.ToListAsync();

        //    return new PagedResult<AtendimentoResponseDto>
        //    {
        //        Items = items,
        //        TotalCount = totalCount,
        //        PageNumber = pageNumber,
        //        PageSize = pageSize
        //    };
        //}

        public async Task<PagedResult<AtendimentoResponseDto>>
       GetAtendimentoCompletoComPaginacaoAsync(
           int pageNumber,
           int pageSize,
           string? searchTerm = null)
        {
            // 1️⃣ Base da consulta
            var query = _context.Atendimento
                .AsNoTracking()

                // 🔥 FILTRO PRINCIPAL
                // Só traz atendimentos que tenham pelo menos um reclamante PF
                .Where(r => r.GrupoReclamantesAtendimento
                    .Any(gr => gr.PessoaFisica != null))

                .Select(r => new
                {
                    r.IdAtendimento,
                    r.Fato,
                    r.DataCadastro,

                    ControleCodigo = r.ControleAtendimento.Codigo,
                    ControleAnoBase = r.ControleAtendimento.AnoBase,

                    // 🔹 Reclamantes: somente PF válidos
                    Reclamantes = r.GrupoReclamantesAtendimento
                        .Where(gr => gr.PessoaFisica != null)
                        .Select(gr => new
                        {
                            Nome = gr.PessoaFisica.Nome,
                            Cpf = gr.PessoaFisica.Cpf
                        }),

                    // 🔹 Reclamadas (mantém como está)
                    Reclamadas = r.GrupoReclamadasAtendimento
                        .Where(gr => gr.PessoaJuridica != null)
                        .Select(gr => new
                        {
                            Nome = gr.PessoaJuridica.Nome,
                            Cnpj = gr.PessoaJuridica.Cnpj
                        })
                });

            // 2️⃣ Filtro de busca
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();

                query = query.Where(r =>
                    r.ControleCodigo.ToString().Contains(term) ||
                    r.ControleAnoBase.ToString().Contains(term) ||

                    r.Reclamantes.Any(gr =>
                        gr.Nome.ToLower().Contains(term) ||
                        (gr.Cpf != null && gr.Cpf.Contains(term))) ||

                    r.Reclamadas.Any(gr =>
                        gr.Nome.ToLower().Contains(term) ||
                        (gr.Cnpj != null && gr.Cnpj.Contains(term)))
                );
            }

            // 3️⃣ Total
            var totalCount = await query.CountAsync();

            // 4️⃣ Paginação + DTO
            var items = await query
                .OrderBy(r => r.ControleCodigo)
                .ThenBy(r => r.ControleAnoBase)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new AtendimentoResponseDto
                {
                    IdAtendimento = r.IdAtendimento,

                    Codigo = r.ControleCodigo.HasValue
                        ? r.ControleCodigo.Value.ToString()
                        : null,

                    AnoBase = r.ControleAnoBase,
                    Fato = r.Fato,
                    DataCadastro = r.DataCadastro,

                    GrupoReclamantesAtendimento =
                        r.Reclamantes.Select(x => x.Nome).ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Reclamantes.Select(x => x.Cpf).ToList(),

                    GrupoReclamadasAtendimento =
                        r.Reclamadas.Select(x => x.Nome).ToList(),

                    GrupoReclamadasAtendimentoCnpj =
                        r.Reclamadas.Select(x => x.Cnpj).ToList()
                })
                .ToListAsync();

            // 5️⃣ Retorno
            return new PagedResult<AtendimentoResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }



        public async Task<PagedResult<AtendimentoResponseDto>>
    GetAtendimentoCompletoPJComPaginacaoAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm = null)
        {
            // 1️⃣ Base da consulta
            var query = _context.Atendimento
                .AsNoTracking()

                // 🔥 FILTRO PRINCIPAL
                // Só traz atendimentos que tenham pelo menos um reclamante PF
                .Where(r => r.GrupoReclamantesAtendimentoPJ
                    .Any(gr => gr.PessoaPJ != null))

                .Select(r => new
                {
                    r.IdAtendimento,
                    r.Fato,
                    r.DataCadastro,

                    ControleCodigo = r.ControleAtendimento.Codigo,
                    ControleAnoBase = r.ControleAtendimento.AnoBase,

                    // 🔹 Reclamantes: somente PF válidos
                    Reclamantes = r.GrupoReclamantesAtendimentoPJ
                        .Where(gr => gr.PessoaPJ != null)
                        .Select(gr => new
                        {
                            Nome = gr.PessoaPJ.Nome,
                            Cpf = gr.PessoaPJ.Cnpj
                        }),

                    // 🔹 Reclamadas (mantém como está)
                    Reclamadas = r.GrupoReclamadasAtendimento
                        .Where(gr => gr.PessoaJuridica != null)
                        .Select(gr => new
                        {
                            Nome = gr.PessoaJuridica.Nome,
                            Cnpj = gr.PessoaJuridica.Cnpj
                        })
                });

            // 2️⃣ Filtro de busca
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();

                query = query.Where(r =>
                    r.ControleCodigo.ToString().Contains(term) ||
                    r.ControleAnoBase.ToString().Contains(term) ||

                    r.Reclamantes.Any(gr =>
                        gr.Nome.ToLower().Contains(term) ||
                        (gr.Cpf != null && gr.Cpf.Contains(term))) ||

                    r.Reclamadas.Any(gr =>
                        gr.Nome.ToLower().Contains(term) ||
                        (gr.Cnpj != null && gr.Cnpj.Contains(term)))
                );
            }

            // 3️⃣ Total
            var totalCount = await query.CountAsync();

            // 4️⃣ Paginação + DTO
            var items = await query
                .OrderBy(r => r.ControleCodigo)
                .ThenBy(r => r.ControleAnoBase)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new AtendimentoResponseDto
                {
                    IdAtendimento = r.IdAtendimento,

                    Codigo = r.ControleCodigo.HasValue
                        ? r.ControleCodigo.Value.ToString()
                        : null,

                    AnoBase = r.ControleAnoBase,
                    Fato = r.Fato,
                    DataCadastro = r.DataCadastro,

                    GrupoReclamantesAtendimento =
                        r.Reclamantes.Select(x => x.Nome).ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.Reclamantes.Select(x => x.Cpf).ToList(),

                    GrupoReclamadasAtendimento =
                        r.Reclamadas.Select(x => x.Nome).ToList(),

                    GrupoReclamadasAtendimentoCnpj =
                        r.Reclamadas.Select(x => x.Cnpj).ToList()
                })
                .ToListAsync();

            // 5️⃣ Retorno
            return new PagedResult<AtendimentoResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


        public async Task<AtendimentoResponseDto> GetAtendimentoConsultaEditcaoAsync(int codigo, string anoBase)
        {
            var resultado = await _context.Atendimento
             .Where(a => a.ControleAtendimento.Codigo == codigo && a.ControleAtendimento.AnoBase == anoBase)
             .Select(a => new AtendimentoResponseDto
             {
                 Codigo = a.ControleAtendimento.Codigo.ToString(),
                 AnoBase = a.ControleAtendimento.AnoBase,
                 IdAtendimento = a.IdAtendimento,
                 IdUsuario = a.Usuario.IdUsuario,

                 Fato = a.Fato,
                 DataCadastro = a.DataCadastro,

                 // Nomes dos Reclamantes
                 GrupoReclamantesAtendimento = a.GrupoReclamantesAtendimento
                     .Select(gr => gr.PessoaFisica.Nome)
                     .ToList(),

                 // CPFs dos Reclamantes
                 GrupoReclamantesAtendimentoCpf = a.GrupoReclamantesAtendimento
                     .Select(gr => gr.PessoaFisica.Cpf ?? "")
                     .ToList(),

                 // Nomes das Reclamadas
                 GrupoReclamadasAtendimento = a.GrupoReclamadasAtendimento
                     .Select(gr => gr.PessoaJuridica.Nome)
                     .ToList(),

                 // CNPJs das Reclamadas
                 GrupoReclamadasAtendimentoCnpj = a.GrupoReclamadasAtendimento
                     .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                     .ToList(),

                 // Nome do Usuário

             })
             .FirstOrDefaultAsync();

            return resultado;

        }
        public async Task<List<Atendimento>> GetAtendimentoEntreDatasAsync(DateTime inicio, DateTime fim)
        {
            throw new NotImplementedException();
        }
        public async Task<Atendimento> GetById(Guid idAtendimento)
        {
            return _context.Set<Atendimento>().Find(idAtendimento);
        }
        public async Task<Atendimento> GetByIdControleAtendimento(Guid idAtendimento)
        {
            return await _context.Set<Atendimento>()
       .FirstOrDefaultAsync(r => r.IdAtendimento == idAtendimento);
        }
        public async Task<Atendimento> GetByCodigoAnoBaseAtendimento(int codigo, string anoBase)
        {
            int anoBaseInt = int.Parse(anoBase); // ou int.TryParse para mais segurança
            return await _context.Set<Atendimento>()
                .FirstOrDefaultAsync(r => r.ControleAtendimento.Codigo == codigo && r.ControleAtendimento.AnoBase == anoBase);
        }
        public async Task<AtendimentoResponseDto> ObterRelatorioAtendimento(int codigo, string anoBase)
        {
            return await _context.Atendimento
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(r => r.GrupoReclamantesAtendimento)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoReclamadasAtendimento)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoRepresentanteAtendimentoFisico)
                    .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoJuridico)
                    .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.ControleAtendimento)
                .Where(r => r.ControleAtendimento.Codigo == codigo && r.ControleAtendimento.AnoBase == anoBase)
                .Select(r => new AtendimentoResponseDto
                {
                    Codigo = r.ControleAtendimento.Codigo.ToString(),
                    AnoBase = r.ControleAtendimento.AnoBase,
                    Fato = r.Fato,
                    Protocolo = r.Protocolo,
                    Prazo = r.Prazo,
                    DataCadastro = r.DataCadastro,
                    NomeStatus = r.AtendimentoStatus.NomeStatus,
                    Usuario = r.Usuario.Pessoa.Nome,

                    // Listas de Reclamantes / Reclamadas
                    GrupoReclamantesAtendimento = r.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    GrupoReclamadasAtendimento = r.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    // Representantes
                    GrupoRepresentanteAtendimentoFisico = r.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome)
                        .ToList(),

                    GrupoRepresentanteAtendimentoJuridica = r.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<AtendimentoResponseDto> ObterRelatorioAtendimentoPJ(int codigo, string anoBase)
        {
            return await _context.Atendimento
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(r => r.GrupoReclamantesAtendimentoPJ)
                    .ThenInclude(gr => gr.PessoaPJ)
                .Include(r => r.GrupoReclamadasAtendimento)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoRepresentanteAtendimentoFisico)
                    .ThenInclude(rep => rep.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoJuridico)
                    .ThenInclude(rep => rep.PessoaJuridica)
                .Include(r => r.ControleAtendimento)
                .Where(r => r.ControleAtendimento.Codigo == codigo && r.ControleAtendimento.AnoBase == anoBase)
                .Select(r => new AtendimentoResponseDto
                {
                    Codigo = r.ControleAtendimento.Codigo.ToString(),
                    AnoBase = r.ControleAtendimento.AnoBase,
                    Fato = r.Fato,
                    Protocolo = r.Protocolo,
                    Prazo = r.Prazo,
                    DataCadastro = r.DataCadastro,
                    NomeStatus = r.AtendimentoStatus.NomeStatus,
                    Usuario = r.Usuario.Pessoa.Nome,

                    // Listas de Reclamantes / Reclamadas
                    GrupoReclamantesAtendimento = r.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    GrupoReclamadasAtendimento = r.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    // Representantes
                    GrupoRepresentanteAtendimentoFisico = r.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome)
                        .ToList(),

                    GrupoRepresentanteAtendimentoJuridica = r.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<Atendimento> ObterRelatorioAtendimentoUpdate(Guid idAtendimento)
        {
            return await _context.Atendimento
                .Include(r => r.ControleAtendimento)
                .Include(r => r.AtendimentoStatus) // <--- INCLUIR STATUS
                .Include(r => r.GrupoReclamadasAtendimento)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoReclamantesAtendimento)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoFisico)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoJuridico)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoArtigosAtendimento)
                    .ThenInclude(r => r.Artigo)
                .FirstOrDefaultAsync(r => r.IdAtendimento == idAtendimento);
        }
        public async Task<Atendimento> ObterRelatorioAtendimentoUpdatePJ(Guid idAtendimento)
        {
            return await _context.Atendimento
                .Include(r => r.ControleAtendimento)
                .Include(r => r.AtendimentoStatus) // <--- INCLUIR STATUS
                .Include(r => r.GrupoReclamadasAtendimento)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoReclamantesAtendimentoPJ)
                    .ThenInclude(gr => gr.PessoaPJ)
                .Include(r => r.GrupoRepresentanteAtendimentoFisico)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoRepresentanteAtendimentoJuridico)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoArtigosAtendimento)
                    .ThenInclude(r => r.Artigo)
                .FirstOrDefaultAsync(r => r.IdAtendimento == idAtendimento);
        }
        public async Task<(int? Codigo, string? AnoBase)> ObterCodigoEAnoBaseAsync(Guid idAtendimento)
        {
            var result = await _context.Atendimento
                .Where(a => a.IdAtendimento == idAtendimento)
                .Select(a => new
                {
                    Codigo = (int?)a.ControleAtendimento.Codigo,
                    AnoBase = a.ControleAtendimento.AnoBase
                })
                .FirstOrDefaultAsync();

            return result != null ? (result.Codigo, result.AnoBase) : (null, null);
        }

        public async Task<List<AtendimentoResponseDto>> GetAtendimentoPorPeriodosAsync(DateTime dtInicial, DateTime dtFinal)
        {
            var resultado = await _context.Atendimento
                .Include(r => r.ControleAtendimento)
                .Include(r => r.Usuario).ThenInclude(u => u.Pessoa)
                .Include(r => r.GrupoReclamantesAtendimento).ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoReclamadasAtendimento).ThenInclude(gr => gr.PessoaJuridica)
                .Where(r => r.DataCadastro >= dtInicial && r.DataCadastro <= dtFinal)
                .Select(r => new AtendimentoResponseDto
                {
                    IdAtendimento = r.IdAtendimento,
                    Codigo = r.ControleAtendimento.Codigo.ToString(),
                    AnoBase = r.ControleAtendimento.AnoBase,
                    Fato = r.Fato,
                    DataCadastro = r.DataCadastro,


                    GrupoReclamantesAtendimento = r.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    GrupoReclamantesAtendimentoCpf = r.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Cpf ?? "")
                        .ToList(),

                    GrupoReclamadasAtendimento = r.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    GrupoReclamadasAtendimentoCnpj = r.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                        .ToList(),


                })
                .ToListAsync();

            return resultado;
        }
        public Task<List<AtendimentoResponseDto>> GetAtendimentoComGrupoReclamacadasAsync()
        {
            throw new NotImplementedException();
        }
        public async Task<List<AtendimentoResponseDto>> GetAtendimentoCompletaByIdAsync(Guid id)
        {
            var resultado = await _context.Atendimento
                .Where(a => a.IdAtendimento == id)
                .OrderBy(a => Convert.ToInt32(a.ControleAtendimento.Codigo))
                .ThenBy(a => a.ControleAtendimento.AnoBase)
                .Select(a => new AtendimentoResponseDto
                {
                    Codigo = a.ControleAtendimento.Codigo.HasValue
                        ? a.ControleAtendimento.Codigo.Value.ToString()
                        : string.Empty,
                    AnoBase = a.ControleAtendimento.AnoBase,
                    IdAtendimento = a.IdAtendimento,
                    IdControleAtendimento = a.IdControleAtendimento,
                    Fato = a.Fato,
                    DataAtaualizacao = a.DataAtualizacao,
                    DataCadastro = a.DataCadastro,
                    Protocolo = a.Protocolo,
                    IdUsuario = a.IdUsuario,
                    IdAtendimentoStatus = a.AtendimentoStatus.IdAtendimentoStatus,
                    Prazo = a.Prazo,

                    // Reclamantes
                    GrupoReclamantesAtendimentoSimples = a.GrupoReclamantesAtendimento
                        .Select(gr => new PessoaSimplesDto
                        {
                            Id = gr.PessoaFisica.IdPessoa ?? Guid.Empty,
                            Nome = gr.PessoaFisica.Nome
                        }).ToList(),
                    GrupoReclamantesAtendimento = a.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Nome).ToList(),
                    GrupoReclamantesAtendimentoCpf = a.GrupoReclamantesAtendimento
                        .Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),

                    // Reclamadas
                    GrupoReclamadasAtendimentoSimples = a.GrupoReclamadasAtendimento
                        .Select(gr => new PessoaSimplesDto
                        {
                            Id = gr.PessoaJuridica.IdPessoa ?? Guid.Empty,
                            Nome = gr.PessoaJuridica.Nome
                        }).ToList(),
                    GrupoReclamadasAtendimento = a.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = a.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // Representantes Físicos
                    GrupoRepresentanteAtendimentoFisicoSimples = a.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => new PessoaSimplesDto
                        {
                            Id = rep.PessoaFisica.IdPessoa ?? Guid.Empty,
                            Nome = rep.PessoaFisica.Nome
                        }).ToList(),
                    GrupoRepresentanteAtendimentoFisico = a.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome).ToList(),
                    GrupoRepresentanteAtendimentoFisicoCpf = a.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Cpf ?? "").ToList(),

                    // Representantes Jurídicos
                    GrupoRepresentanteAtendimentoJuridicaSimples = a.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => new PessoaSimplesDto
                        {
                            Id = rep.PessoaJuridica.IdPessoa ?? Guid.Empty,
                            Nome = rep.PessoaJuridica.Nome
                        }).ToList(),
                    GrupoRepresentanteAtendimentoJuridica = a.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome).ToList(),
                    GrupoRepresentanteAtendimentoJuridicaCnpj = a.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Cnpj ?? "").ToList(),

                    // Artigos
                    GrupoArtigosSimples = a.GrupoArtigosAtendimento
                        .Select(ga => new ArtigoSimplesDto
                        {
                            IdArtigo = ga.Artigo.IdArtigo ?? Guid.Empty,
                            Titulo = ga.Artigo.Titulo
                        }).ToList(),


                    Usuario = a.Usuario.Pessoa.Nome
                })
                .ToListAsync();

            return resultado;
        }


        public async Task<List<AtendimentoResponseDto>> GetAtendimentoCompletoPJByIdAsync(Guid id)
        {
            var resultado = await _context.Atendimento
                .Where(a => a.IdAtendimento == id)
                .OrderBy(a => Convert.ToInt32(a.ControleAtendimento.Codigo))
                .ThenBy(a => a.ControleAtendimento.AnoBase)
                .Select(a => new AtendimentoResponseDto
                {
                    Codigo = a.ControleAtendimento.Codigo.HasValue
                        ? a.ControleAtendimento.Codigo.Value.ToString()
                        : string.Empty,
                    AnoBase = a.ControleAtendimento.AnoBase,
                    IdAtendimento = a.IdAtendimento,
                    IdControleAtendimento = a.IdControleAtendimento,
                    Fato = a.Fato,
                    DataAtaualizacao = a.DataAtualizacao,
                    DataCadastro = a.DataCadastro,
                    Protocolo = a.Protocolo,
                    IdUsuario = a.IdUsuario,
                    IdAtendimentoStatus = a.AtendimentoStatus.IdAtendimentoStatus,
                    Prazo = a.Prazo,

                    // Reclamantes
                    GrupoReclamantesAtendimentoSimples = a.GrupoReclamantesAtendimentoPJ
                        .Select(gr => new PessoaSimplesDto
                        {
                            Id = gr.PessoaPJ.IdPessoa ?? Guid.Empty,
                            Nome = gr.PessoaPJ.Nome
                        }).ToList(),
                    GrupoReclamantesAtendimento = a.GrupoReclamantesAtendimentoPJ
                        .Select(gr => gr.PessoaPJ.Nome).ToList(),
                    GrupoReclamantesAtendimentoCnpj = a.GrupoReclamantesAtendimentoPJ
                        .Select(gr => gr.PessoaPJ.Cnpj ?? "").ToList(),

                    // Reclamadas
                    GrupoReclamadasAtendimentoSimples = a.GrupoReclamadasAtendimento
                        .Select(gr => new PessoaSimplesDto
                        {
                            Id = gr.PessoaJuridica.IdPessoa ?? Guid.Empty,
                            Nome = gr.PessoaJuridica.Nome
                        }).ToList(),
                    GrupoReclamadasAtendimento = a.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasAtendimentoCnpj = a.GrupoReclamadasAtendimento
                        .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),

                    // Representantes Físicos
                    GrupoRepresentanteAtendimentoFisicoSimples = a.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => new PessoaSimplesDto
                        {
                            Id = rep.PessoaFisica.IdPessoa ?? Guid.Empty,
                            Nome = rep.PessoaFisica.Nome
                        }).ToList(),
                    GrupoRepresentanteAtendimentoFisico = a.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Nome).ToList(),
                    GrupoRepresentanteAtendimentoFisicoCpf = a.GrupoRepresentanteAtendimentoFisico
                        .Select(rep => rep.PessoaFisica.Cpf ?? "").ToList(),

                    // Representantes Jurídicos
                    GrupoRepresentanteAtendimentoJuridicaSimples = a.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => new PessoaSimplesDto
                        {
                            Id = rep.PessoaJuridica.IdPessoa ?? Guid.Empty,
                            Nome = rep.PessoaJuridica.Nome
                        }).ToList(),
                    GrupoRepresentanteAtendimentoJuridica = a.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Nome).ToList(),
                    GrupoRepresentanteAtendimentoJuridicaCnpj = a.GrupoRepresentanteAtendimentoJuridico
                        .Select(rep => rep.PessoaJuridica.Cnpj ?? "").ToList(),

                    // Artigos
                    GrupoArtigosSimples = a.GrupoArtigosAtendimento
                        .Select(ga => new ArtigoSimplesDto
                        {
                            IdArtigo = ga.Artigo.IdArtigo ?? Guid.Empty,
                            Titulo = ga.Artigo.Titulo
                        }).ToList(),


                    Usuario = a.Usuario.Pessoa.Nome
                })
                .ToListAsync();

            return resultado;
        }
        public async Task<AtendimentoResponseDto> ConsultarReclamacaAtendimento(
      int codigo,
      string anoBase)
        {
            var resultado = await _context.Atendimento
                .AsNoTracking()
                .Where(r =>
                    r.ControleAtendimento.Codigo == codigo &&
                    r.ControleAtendimento.AnoBase == anoBase)
                .Select(r => new AtendimentoResponseDto
                {
                    IdAtendimento = r.IdAtendimento,
                    IdControleAtendimento = r.ControleAtendimento.IdControleAtendimento,
                    Codigo = r.ControleAtendimento.Codigo.ToString(),
                    AnoBase = r.ControleAtendimento.AnoBase,
                    Fato = r.Fato,
                    DataCadastro = r.DataCadastro,

                    // =========================
                    // 🔹 RECLAMANTES
                    // PF -> PJ (RECLAMADAS)
                    // =========================

                    GrupoReclamantesAtendimento =
                        r.GrupoReclamantesAtendimento.Any()
                            ? r.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Nome)
                                .ToList()
                            : r.GrupoReclamadasAtendimento
                                .Select(gr => gr.PessoaJuridica.Nome)
                                .ToList(),

                    GrupoReclamantesAtendimentoCpf =
                        r.GrupoReclamantesAtendimento.Any()
                            ? r.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Cpf ?? "")
                                .ToList()
                            : new List<string>(),

                    GrupoReclamantesAtendimentoCnpj =
                        !r.GrupoReclamantesAtendimento.Any()
                            ? r.GrupoReclamadasAtendimento
                                .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                                .ToList()
                            : new List<string>(),

                    // =========================
                    // 🔹 RECLAMADAS
                    // =========================

                    GrupoReclamadasAtendimento =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoReclamadasAtendimentoCnpj =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    // =========================
                    // 🔹 REPRESENTANTES PJ
                    // =========================

                    GrupoRepresentanteAtendimentoJuridica =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    // =========================
                    // 🔹 ARTIGOS
                    // =========================

                    GrupoArtigos =
                        r.GrupoArtigosAtendimento
                            .Where(ga => ga.Artigo != null)
                            .Select(ga => ga.Artigo.Titulo ?? "")
                            .Distinct()
                            .ToList(),

                    Usuario = r.Usuario.Pessoa.Nome
                })
                .FirstOrDefaultAsync();

            return resultado;
        }



        public async Task<AtendimentoResponseDto>
     GetGrupoAtendimentoReclamacao(Guid idAtendimento)
        {
            var resultado = await _context.Atendimento
                .AsNoTracking()
                .Where(r => r.IdAtendimento == idAtendimento)
                .Select(r => new AtendimentoResponseDto
                {
                    IdAtendimento = r.IdAtendimento,
                    Codigo = r.ControleAtendimento.Codigo.ToString(),
                    AnoBase = r.ControleAtendimento.AnoBase,

                    // =========================
                    // 🔹 RECLAMANTES (PF -> PJ)
                    // =========================

                    // Nomes
                    GrupoReclamantesAtendimento =
                        r.GrupoReclamantesAtendimento.Any()
                            ? r.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Nome)
                                .ToList()
                            : r.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Nome)
                                .ToList(),

                    // CPF (somente PF)
                    GrupoReclamantesAtendimentoCpf =
                        r.GrupoReclamantesAtendimento.Any()
                            ? r.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Cpf)
                                .ToList()
                                : r.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Cnpj)
                                .ToList(),

                    // =========================
                    // 🔹 REPRESENTANTES PF
                    // =========================

                    GrupoRepresentanteAtendimentoFisico =
    r.GrupoRepresentanteAtendimentoFisico
        .Select(rep => rep.PessoaFisica.Nome)
        .ToList(),

                    GrupoRepresentanteAtendimentoFisicoCpf =
    r.GrupoRepresentanteAtendimentoFisico
        .Select(rep => rep.PessoaFisica.Cpf ?? "")
        .ToList(),

                    // =========================
                    // 🔹 RECLAMADAS (PJ)
                    // =========================

                    GrupoReclamadasAtendimento =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome)
                            .ToList(),

                    GrupoReclamadasAtendimentoCnpj =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                            .ToList(),

                    // =========================
                    // 🔹 REPRESENTANTES PJ
                    // =========================

                    GrupoRepresentanteAtendimentoJuridica =
    r.GrupoRepresentanteAtendimentoJuridico
        .Select(rep => rep.PessoaJuridica.Nome)
        .ToList(),

                    GrupoRepresentanteAtendimentoJuridicaCnpj =
    r.GrupoRepresentanteAtendimentoJuridico
        .Select(rep => rep.PessoaJuridica.Cnpj ?? "")
        .ToList(),

                    // =========================
                    // 🔹 ARTIGOS
                    // =========================

                    GrupoArtigos =
                        r.GrupoArtigosAtendimento
                            .Where(ga => ga.Artigo != null)
                            .Select(ga => ga.Artigo.Titulo ?? "")
                            .Distinct()
                            .ToList(),

                    // =========================
                    // 🔹 USUÁRIO
                    // =========================

                    Usuario = r.Usuario.Pessoa.Nome
                })
                .FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<List<AtendimentoAgrupado>> GetGraficoAtendimentoAsync()
        {
            var anoAtual = DateTime.Now.Year;

            return await _context.Atendimento
                .Where(r => r.DataCadastro.HasValue && r.DataCadastro.Value.Year == anoAtual)
                .GroupBy(r => new
                {
                    Mes = r.DataCadastro.Value.Month,
                    Tipo = r.AtendimentoStatus.NomeStatus
                })
                .Select(g => new AtendimentoAgrupado
                {
                    Mes = g.Key.Mes,
                    Tipo = g.Key.Tipo,
                    Quantidade = g.Count()
                })
                .OrderBy(g => g.Mes)
                .AsNoTracking() // 🚀 leitura mais rápida
                .ToListAsync();
        }

        public async Task<List<AtendimentoResponseDto>> GetUltimas5AtendimentosAsync()
        {
            return await _context.Atendimento
                .AsNoTracking()
                .OrderByDescending(r => r.DataCadastro)
                .Take(5)
                .Select(r => new AtendimentoResponseDto
                {
                    IdAtendimento = r.IdAtendimento,
                    DataCadastro = r.DataCadastro,

                    Codigo = r.ControleAtendimento.Codigo != null
                        ? r.ControleAtendimento.Codigo.ToString()
                        : string.Empty,

                    AnoBase = r.ControleAtendimento.AnoBase,
                    Prazo = r.Prazo,
                    NomeStatus = r.AtendimentoStatus.NomeStatus,

                    // =========================
                    // 🔹 RECLAMANTES (PF → PJ)
                    // =========================
                    GrupoReclamantesAtendimento =
                        r.GrupoReclamantesAtendimento.Any()
                            ? r.GrupoReclamantesAtendimento
                                .Select(gr => gr.PessoaFisica.Nome)
                                .ToList()
                            : r.GrupoReclamantesAtendimentoPJ
                                .Select(gr => gr.PessoaPJ.Nome)
                                .ToList(),

                    // =========================
                    // 🔹 RECLAMADAS (PJ)
                    // =========================
                    GrupoReclamadasAtendimento =
                        r.GrupoReclamadasAtendimento
                            .Select(gr => gr.PessoaJuridica.Nome)
                            .ToList()
                })
                .ToListAsync();
        }


        public Task<AtendimentoResponseDto> ObterRelatorioAtendimentoUpdate(int codigo, string anoBase)
        {
            throw new NotImplementedException();
        }

    
    }
}


