using Microsoft.EntityFrameworkCore.Storage;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    /// <summary>
    /// Unidade de trabalho para o EntityFramework
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        //atributo para armazenar o contexto
        private readonly SqlServerContext _context;
        //construtor para injeção de dependência
        public UnitOfWork(SqlServerContext context)
        {
            _context = context;
        }
        #region Repositórios
        private IPessoaRepository? _pessoaRepository;  
        public IFailedLoginAttemptRepository FailedLoginAttemptRepository => new FailedLoginAttemptRepository(_context);
        public IPessoaRepository PessoaRepository => _pessoaRepository ??= new PessoaRepository(_context);
        public IUsuarioRepository UsuarioRepository => new UsuarioRepository(_context);
        public ISexoRepository SexoRepository => new SexoRepository(_context);
        public INivelRepository NivelRepository => new NivelRepository(_context);
        public IEnderecoRepository EnderecoRepository => new EnderecoRepository(_context);
        public ISetoresRepository SetoresRepository => new SetoresRepository(_context);
        public IGrupoSetoresRepository GrupoSetoresRepository => new GrupoSetoresRepository(_context);
        public IGrupoNiveisRepository GrupoNiveisRepository => new GrupoNiveisRepository(_context);
        public IControleDenunciaRepository ControleDenunciaRepository => new ControleDenunciaRepository(_context);
        public IControleReclamacaoRepository ControleReclamacaoRepository => new ControleReclamacaoRepository(_context);      
        public IDenunciaRepository DenunciaRepository => new DenunciaRepository(_context);
        public IReclamacaoRepository ReclamacaoRepository => new ReclamacaoRepository(_context);
        public IGrupoReclamadasRepository GrupoReclamadasRepository => new GrupoReclamadasRepository(_context);
        public IGrupoReclamantesRepository GrupoReclamantesRepository => new GrupoReclamantesRepository(_context);
        public IGrupoReclamantesPJRepository GrupoReclamantesPJRepository => new GrupoReclamantesPJRepository(_context);
        public IAcordosRepository AcordosRepository => new AcordosRepository(_context);
        public IControleAtaRepository ControleAtaRepository => new ControleAtaRepository(_context);
        public IAtaAudienciaRepository AtaAudienciaRepository => new AtaAudienciaRepository(_context);
        public IGrupoReclamandasAtendimentoRepository GrupoReclamadasAtendimentoRepository => new GrupoReclamadasAtendimentoRepository(_context);
        public IGrupoReclamantesAtendimentoRepository GrupoReclamantesAtendimentoRepository => new GrupoReclamantesAtendimentoRepository(_context);
        public IAtendimentoRepository AtendimentoRepository => new AtendimentoRepository(_context);
        public IControleAtendimentoRepository ControleAtendimentoRepository => new ControleAtendimentoRepository(_context);
        public IResultadoRepository ResultadoRepository => new ResultadoRepository(_context);
        public INotificaoIntimacaoRepository NotificaoIntimacaoRepository => new NotificacaoIntimacaoRepository(_context);
        public IControleNotificacaoIntimacaoRepository ControleNotificacaoIntimacaoRepository => new ControleNotificacaoIntimacaoRepository(_context);
        public IDenunciaHistoricoRepository DenunciaHistoricoRepository => new DenunciaHistoricoRepository(_context);       
        public IPessoaHistoricoRepository PessoaHistoricoRepository => new PessoaHistoricoRepository(_context);
        public IReclamacaoHistoricoRepository HistoricoReclamacaoRepository =>  new ReclamacaoHistoricoRepository(_context);
        public IAtaAudienciaHistoricoRepository HistoricoAtaAudienciaRepository => new AtaAudienciaHistoricoRepository(_context);
        public IArtigoRepository ArtigoRepository => new ArtigoRepository(_context);
        public IGrupoRepresentanteAtendimentoJuridicoRepository GrupoRepresentanteAtendimentoJuridicoRepository =>  new GrupoRepresentanteAtendimentoJuridicoRepository(_context);
        public IGrupoRepresentanteAtendimentoFisicoRepository GrupoRepresenteAtendimetoFisicoRepository  =>  new GrupoRepresententeAtendimentoFisicoRepository(_context);
        public IGrupoArtigoAtendimentoRepository GrupoArtigoAtendimentoRepository =>  new GrupoArtigoAtendimentoRepository(_context);
        public IAtendimentoHistoricoRepository AtendimentoHistoricoRepository => new AtendimentoHistoricoRepository(_context);
        public IAtendimentoStatusRepository AtendimentoStatusRepository => new AtendimentoStatusRepository(_context);
        public IPaAdminRepository PaAdminRepository => new PaAdminRepository(_context);
        public IPaAdminHistoricoRepository PaAdminHistoricoRepository => new PaAdminHistoricoRepository(_context);
        public ILocaisRepository LocaisRepository => new LocaisRepository(_context);
 
        public INotificacaoIntimacaoHistoricoRepository NotificacaoIntimacaoHistoricoRepository => new NotificacaoIntimacaoHistoricoRepository(_context);

        public IFotosRepository FotosRepository => new FotosRepository(_context);

        public IGrupoArtigoDenunciaRepository GrupoArtigoDenunciaRepository =>  new GrupoArtigoDenunciaRepository(_context);

        public IGrupoReclamadasDenunciaRepository GrupoReclamadasDenunciaRepository =>  new GrupoReclamadasDenunciaRepository(_context);

        public IGrupoReclamantesDenunciaRepository GrupoReclamantesDenunciaRepository =>  new GrupoReclamantesDenunciaRepository(_context);
        public ILoginHistoryRepository LoginHistoryRepository => new LoginHistoryRepository(_context);

        public IGrupoReclamantesAtendimentoPJRepository GrupoReclamantesAtendimentoPJRepository =>new GrupoReclamantesAtendimentoPJRepository(_context);








        //public IReclamacaoRepository ReclamacaoRepository => new ReclamacaoRepository(_context);
        #endregion

        //atributo para gerenciamento das transações em banco de dados
        private IDbContextTransaction _transaction;

        public async Task BeginTransactionAsync()
        {
            if (_transaction == null)
                _transaction = await _context.Database.BeginTransactionAsync();
        }
        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await _transaction.RollbackAsync();
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync(); // <- Libera a transação do EF
                _transaction = null;              // <- Evita reuso da transação finalizada
            }
        }
        // Implementando o método ConsultarPorCpfEmailOuNome para que esteja disponível no UnitOfWork

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
            if (_transaction != null)
                _transaction.Dispose();
        }

    }
}
