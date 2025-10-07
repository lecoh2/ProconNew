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
        public async Task<PaAdminResponseDto> GetPaAdminCompletoAsync(Guid IdPa)
        {
            var resultado = await _context.PaAdmin
           .Where(r => r.IdPa == IdPa)
           .Select(r => new PaAdminResponseDto
           {
               PaNumero = r.PaNumero,
               Ano = r.Ano,
               IdReclamacao = r.IdReclamacao,
               //Descricao = r.Descricao,
               //DataAudiencia = r.DataAudiencia,
               //Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,

               //Usuario = r.Usuario.Pessoa.Nome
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

        public async Task<ReclamacaoResponseDto> GetReclamacaoPa(int codigo, string anoBase)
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
                    UsuarioAtendimento = r.Atendimento.Usuario.Pessoa.Nome,
                    JaVirouAudiencia = _context.AtaAudiencia.Any(a => a.IdReclamacao == r.IdReclamacao)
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






    }
}

