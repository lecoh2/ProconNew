using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Contracts.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IPessoaRepository PessoaRepository { get; }
        ILoginHistoryRepository LoginHistoryRepository { get; }
        IFailedLoginAttemptRepository FailedLoginAttemptRepository { get; }
        IUsuarioRepository UsuarioRepository { get; }
        IGrupoSetoresRepository GrupoSetoresRepository { get; }
        IGrupoNiveisRepository GrupoNiveisRepository { get; }
        IGrupoReclamadasRepository GrupoReclamadasRepository { get; }
        IGrupoReclamantesRepository GrupoReclamantesRepository { get; }
        IGrupoReclamantesPJRepository GrupoReclamantesPJRepository { get; }
        
        IGrupoReclamandasAtendimentoRepository GrupoReclamadasAtendimentoRepository { get; }
        IGrupoReclamantesAtendimentoRepository GrupoReclamantesAtendimentoRepository { get; }
        IGrupoReclamantesAtendimentoPJRepository GrupoReclamantesAtendimentoPJRepository { get; }
        IGrupoRepresentanteAtendimentoFisicoRepository GrupoRepresenteAtendimetoFisicoRepository { get; }
        IGrupoRepresentanteAtendimentoJuridicoRepository GrupoRepresentanteAtendimentoJuridicoRepository { get; }
        IGrupoArtigoAtendimentoRepository GrupoArtigoAtendimentoRepository { get; }
        IGrupoArtigoDenunciaRepository GrupoArtigoDenunciaRepository { get; }
        IGrupoReclamadasDenunciaRepository GrupoReclamadasDenunciaRepository { get; }
        IGrupoReclamantesDenunciaRepository GrupoReclamantesDenunciaRepository { get; }
        IAtendimentoRepository AtendimentoRepository { get; }
        IPaAdminRepository PaAdminRepository { get; }
        IAtendimentoHistoricoRepository AtendimentoHistoricoRepository { get; }
        ISexoRepository SexoRepository { get; }
        INivelRepository NivelRepository { get; }
        IFotosRepository FotosRepository { get; }
        IEnderecoRepository EnderecoRepository { get; }
        ISetoresRepository SetoresRepository { get; }
        IControleDenunciaRepository ControleDenunciaRepository { get; }
        IControleReclamacaoRepository ControleReclamacaoRepository { get; }
        IControleAtendimentoRepository ControleAtendimentoRepository { get; }
        IControleNotificacaoIntimacaoRepository ControleNotificacaoIntimacaoRepository { get; }
        IControleAtaRepository ControleAtaRepository { get; }       
        IDenunciaRepository DenunciaRepository { get; }
        IReclamacaoRepository ReclamacaoRepository { get; }
        ILocaisRepository LocaisRepository { get; }
        INotificaoIntimacaoRepository NotificaoIntimacaoRepository { get; }
        IAtaAudienciaRepository AtaAudienciaRepository { get; }
        IAcordosRepository AcordosRepository { get; }
        IArtigoRepository ArtigoRepository { get; }
        IResultadoRepository ResultadoRepository { get; }
        IDenunciaHistoricoRepository DenunciaHistoricoRepository { get; }
        IPessoaHistoricoRepository PessoaHistoricoRepository { get; }
        IReclamacaoHistoricoRepository HistoricoReclamacaoRepository { get; }
        IPaAdminHistoricoRepository PaAdminHistoricoRepository { get; }
        IAtaAudienciaHistoricoRepository HistoricoAtaAudienciaRepository { get; }
        IAtendimentoStatusRepository AtendimentoStatusRepository { get; }
        INotificacaoIntimacaoHistoricoRepository NotificacaoIntimacaoHistoricoRepository { get; }
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        // Adicionamos essa linha para disponibilizar a consulta no UnitOfWork
    }
}
