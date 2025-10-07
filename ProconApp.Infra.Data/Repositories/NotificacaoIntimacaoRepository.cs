using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using Microsoft.EntityFrameworkCore;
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

        public async Task<NotificacaoIntimacaoResponseDto> GetConsultaNotificaoIntimacaoAsync(int codigo, string anobase)
        {
            var resultado = await _context.NotificacaoIntimacao
         .Where(r => r.ControleNotificacao.Codigo == codigo && r.ControleNotificacao.AnoBase == anobase)
         .Select(r => new NotificacaoIntimacaoResponseDto
         {
             IdNotificacao = r.IdNotificacao,
             IdControleNotificacao = r.ControleNotificacao.IdControleNotificacao,
             IdUsuario = r.IdUsuario,
             TipoNotificacao=r.TipoNotificacao,
             IdControleReclamacao = r.Reclamacao.ControleReclamacao.IdControleReclamacao,
             Codigo = r.ControleNotificacao.Codigo,
             AnoBase = r.ControleNotificacao.AnoBase,
             Texto = r.Texto,
             NumeroProcesso = r.NumeroProcesso,
             Usuario = r.Usuario.Pessoa.Nome,
             IdReclamacao = r.IdReclamacao,
             DataCadastro=r.DataCadastro
         })
         .FirstOrDefaultAsync();

            return resultado;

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
    }
}


