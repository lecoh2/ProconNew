using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Contracts.Security;
using ProconApp.Domain.Contracts.Services;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Services;
using ProconApp.Infra.Data.Repositories;
using ProconApp.Infra.Security.Services;


namespace ProconApp.Api.Configurations
{
    public class DependencyInjectionConfiguration
    {
        #region Adicionando as injeções de dependência do projeto
        public static void Configure(IServiceCollection services)
        {
            services.AddTransient<IJwtTokenService, JwtTokenService>();

            // Registrar o IUSuarioRepository
            services.AddTransient<IUsuarioRepository, UsuarioRepository>();
            // Registrar o IUsuarioDomainService
            services.AddTransient<IUsuarioDomainService, UsuarioDomainService>();
            // Registrar o ISexoRepository
            services.AddTransient<ISexoRepository, SexoRepository>();
            // Registrar o ISexoDomainService
            services.AddTransient<ISexoDomainService, SexoDomainService>();

            // Registrar o INivelRepository
            services.AddTransient<INivelRepository, NivelRepository>();
            // Registrar o INivelDomainService
            services.AddTransient<INivelDomainService, NivelDomainService>();

            // Registrar o ISetoresRepository
            services.AddTransient<ISetoresRepository, SetoresRepository>();
            // Registrar o ISetoreslDomainService
            services.AddTransient<ISetoresDomainService, SetoresDomainService>();

            // Registrar o IPessoalRepository
            services.AddTransient<IPessoaRepository, PessoaRepository>();
            // Registrar o IPessoaDomainService
            services.AddTransient<IPessoaDomainService, PessoaDomainService>();
            services.AddTransient<IEnderecoRepository, EnderecoRepository>();

            // Registrar o IGrupoAcessoDomainService
          // services.AddTransient<IGrupoAcessoDomainService, GrupoAcessoDomainService>();
            services.AddTransient<IGrupoSeroresRepository, GrupoSetoresRepository>();
            services.AddTransient<IGrupoNiveisRepository, GrupoNiveisRepository>();


            services.AddTransient<ITipoTriagemRepository, TipoTriagemRepository>();
            services.AddTransient<ITipoTriagemDomainService, TipoTriagemDomainService>();
            services.AddTransient<ITriagemRepository, TriagemRepository>();
            services.AddTransient<ITriagemDomainService, TriagemDomainService>();

            services.AddTransient<IReclamacaoRepository, ReclamacaoRepository>();
            services.AddTransient<IReclamacaoDomainService, ReclamacaoDomainService>();

            services.AddTransient<IGrupoReclamadasRepository, GrupoReclamadasRepository>();
            services.AddTransient<IGrupoReclamandasDomainService, GrupoReclamadaDomainService>();

            services.AddTransient<IGrupoReclamantesRepository, GrupoReclamantesRepository>();
            services.AddTransient<IGrupoReclamantesDomainService, GrupoReclamantesDomainService>();

            services.AddTransient<IGrupoReclamandasAtendimentoRepository, GrupoReclamadasAtendimentoRepository>();
            services.AddTransient<IGrupoReclamandasAtendimentoDomainService, GrupoReclamadaAtendimentoDomainService>();

            services.AddTransient<IGrupoReclamantesAtendimentoRepository, GrupoReclamantesAtendimentoRepository>();
            services.AddTransient<IGrupoReclamantesAtendimentoDomainService, GrupoReclamantesAtendimentoDomainService>();

            services.AddTransient<IAcordosRepository, AcordosRepository>();
            services.AddTransient<IAcordoDomainService, AcordosDomainService>();

            services.AddTransient<IArtigoRepository, ArtigoRepository>();
            services.AddTransient<IArtigoDomainService, ArtigoDomainService>();

            services.AddTransient<IAtaAudienciaRepository, AtaAudienciaRepository>();
            services.AddTransient<IAudienciaDomainService, AudienciaDomainService>();

            services.AddTransient<IResultadoRepository, ResultadoRepository>();
            services.AddTransient<IResultadoDomainService, ResultadoDomainService>();

            services.AddTransient<IAtendimentoRepository, AtendimentoRepository>();
            services.AddTransient<IAtendimentoDomainService, AtendimentoDomainService>();

            services.AddTransient<IAtendimentoStatusRepository, AtendimentoStatusRepository>();
            services.AddTransient<IAtendimentoStatusDomainService, AtendimentoStatusDomainService>();

            services.AddTransient<INotificaoIntimacaoRepository, NotificacaoIntimacaoRepository>();
            services.AddTransient<INotificacaoIntimacaoDomainService, NotificacaoIntimacaoDomainService>();


            services.AddTransient<ITriagemHistoricoRepository, TriagemHistoricoRepository>();
            services.AddTransient<ITriagemHistoricoDomainService, TriagemHistoricoDomainService>();

            services.AddTransient<IPessoaHistoricoRepository, PessoaHistoricoRepository>();
            services.AddTransient<IPessoaHistoricoDomainService, PessoaHistoricoDomainService>();

            services.AddTransient<IReclamacaoHistoricoRepository, ReclamacaoHistoricoRepository>();
            services.AddTransient<IReclamacaoHistoricoDomainService, ReclamacaoHistoricoDomainService>();

            services.AddTransient<IAtaAudienciaHistoricoRepository, AtaAudienciaHistoricoRepository>();
            services.AddTransient<IAtaAudienciaHistoricoDomainService, AtaAudienciaHistoricoDomainService>();

            services.AddTransient<IGrupoArtigoAtendimentoRepository, GrupoArtigoAtendimentoRepository>();
            services.AddTransient<IGrupoArtigoAtendimentoDomainService, GrupoArtigoAtendimentoDomainService>();


            services.AddTransient<IAtendimentoHistoricoRepository, AtendimentoHistoricoRepository>();
            services.AddTransient<IAtendimentoHistoricoDomainService, AtendimentoHistoricoDomainService>();

            services.AddTransient<IGrupoReclamandasAtendimentoRepository, GrupoReclamadasAtendimentoRepository>();
            services.AddTransient<IGrupoReclamandasAtendimentoDomainService, GrupoReclamadaAtendimentoDomainService>();

            services.AddTransient<IGrupoReclamantesAtendimentoRepository, GrupoReclamantesAtendimentoRepository>();
            services.AddTransient<IGrupoReclamantesAtendimentoDomainService, GrupoReclamantesAtendimentoDomainService>();


            services.AddTransient<IGrupoRepresentanteAtendimentoFisicoRepository, GrupoRepresententeAtendimentoFisicoRepository>();
            services.AddTransient<IGrupoRepresentanteAtendimentoFisicoDomainService, GrupoRepresentanteAtendimentoFisicoDomainService>();

            services.AddTransient<IGrupoRepresentanteAtendimentoJuridicoRepository, GrupoRepresentanteAtendimentoJuridicoRepository>();
            services.AddTransient<IGrupoRepresentanteAtendimentoJuridicoDomainService, GrupoRepresentanteAtendimentoJuridicoDomainService>();

            services.AddTransient<IPaAdminRepository, PaAdminRepository>();
            services.AddTransient<IPaAdimDomainService, PaAdminDomainService>();

            services.AddTransient<IPaAdminHistoricoRepository, PaAdminHistoricoRepository>();
            services.AddTransient<IPaAdminHistoricoDomainService, PaAdminHistoricoDomainService>();

            services.AddTransient<INotificaoIntimacaoRepository, NotificacaoIntimacaoRepository>();
            services.AddTransient<INotificacaoIntimacaoDomainService, NotificacaoIntimacaoDomainService>();

            services.AddTransient<INotificacaoIntimacaoHistoricoRepository, NotificacaoIntimacaoHistoricoRepository>();
            services.AddTransient<INotificacaoIntimacaoHistoricoDomainService, NotificacaoIntimacaoHistoricoDomainService>();

            services.AddTransient<ILocaisRepository,LocaisRepository>();
            services.AddTransient<ILocaisDomainService, LocaisDomainService>();


        }
        #endregion
    }
}
