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
        IUsuarioRepository UsuarioRepository { get; }
        IGrupoSeroresRepository GrupoAcessoRepository { get; }
        IGrupoReclamadasRepository GrupoReclamadasRepository { get; }
        IGrupoReclamantesRepository GrupoReclamantesRepository { get; }
        IGrupoReclamandasAtendimentoRepository GrupoReclamadasAtendimentoRepository { get; }
        IGrupoReclamantesAtendimentoRepository GrupoReclamantesAtendimentoRepository { get; }
        IGrupoRepresentanteAtendimentoFisicoRepository GrupoRepresenteAtendimetoFisicoRepository { get; }
        IGrupoRepresentanteAtendimentoJuridicoRepository GrupoRepresentanteAtendimentoJuridicoRepository { get; }
        IGrupoArtigoAtendimentoRepository GrupoArtigoAtendimentoRepository { get; }
        IAtendimentoRepository AtendimentoRepository { get; }
        IPaAdminRepository PaAdminRepository { get; }
        IAtendimentoHistoricoRepository AtendimentoHistoricoRepository { get; }
        ISexoRepository SexoRepository { get; }
        INivelRepository NivelRepository { get; }
        IEnderecoRepository EnderecoRepository { get; }
        ISetoresRepository SetoresRepository { get; }
        IControleTriagemRepository ControleTriagemRepository { get; }
        IControleReclamacaoRepository ControleReclamacaoRepository { get; }
        IControleAtendimentoRepository ControleAtendimentoRepository { get; }
        IControleNotificacaoIntimacaoRepository ControleNotificacaoIntimacaoRepository { get; }
        IControleAtaRepository ControleAtaRepository { get; }
        ITipoTriagemRepository TipoTriagemRepository { get; }
        ITriagemRepository TriagemRepository { get; }
        IReclamacaoRepository ReclamacaoRepository { get; }
        ILocaisRepository LocaisRepository { get;  }
        INotificaoIntimacaoRepository NotificaoIntimacaoRepository { get; }
        IAtaAudienciaRepository AtaAudienciaRepository { get; }

        IAcordosRepository AcordosRepository { get; }
        IArtigoRepository ArtigoRepository { get; }
        IResultadoRepository ResultadoRepository { get; }
        ITriagemHistoricoRepository TriagemHistoricoRepository { get; }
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
