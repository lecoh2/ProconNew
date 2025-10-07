using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ProconApp.Domain.Models.Dtos.Acordos;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.AtaAudiencia;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.AtendimentoStatus;
using ProconApp.Domain.Models.Dtos.ControleAtendimentos;
using ProconApp.Domain.Models.Dtos.ControleReclamacoes;
using ProconApp.Domain.Models.Dtos.ControleTriagem;
using ProconApp.Domain.Models.Dtos.Endereco;
using ProconApp.Domain.Models.Dtos.Graficos;
using ProconApp.Domain.Models.Dtos.GrupoAcesso;
using ProconApp.Domain.Models.Dtos.GrupodeSetores;
using ProconApp.Domain.Models.Dtos.GrupoReclamandas;
using ProconApp.Domain.Models.Dtos.GrupoReclamandasAtendimento;
using ProconApp.Domain.Models.Dtos.GrupoReclamantes;
using ProconApp.Domain.Models.Dtos.GrupoReclamantesAtendimento;
using ProconApp.Domain.Models.Dtos.Locais;
using ProconApp.Domain.Models.Dtos.Nivel;
using ProconApp.Domain.Models.Dtos.Notificacao;
using ProconApp.Domain.Models.Dtos.PaAdmin;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Dtos.Resultado;
using ProconApp.Domain.Models.Dtos.Setores;
using ProconApp.Domain.Models.Dtos.Sexo;
using ProconApp.Domain.Models.Dtos.TipoTriagem;
using ProconApp.Domain.Models.Dtos.Triagem;
using ProconApp.Domain.Models.Dtos.TriagemHistorico;
using ProconApp.Domain.Models.Dtos.usuario;
using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using TipoTriagem = ProconApp.Domain.Models.Entities.TipoTriagem;

namespace ProconApp.Domain.Mappings
{
    public class ProfileMap : Profile
    {
        //método construtor
        public ProfileMap()
        {
            #region PaAdmin
            // Entidade -> DTO
            CreateMap<PaAdmin, PaAdminRequestDto>();
            CreateMap<PaAdminUpdateRequestDto, Reclamacao>();
            CreateMap<PaAdmin, PaAdminResponseDto>();
            CreateMap<PaAdminRequestDto, PaAdmin>()
           .ForMember(dest => dest.IdPa, opt => opt.Ignore()) // Id é gerado pelo banco ou pelo serviço
           .ForMember(dest => dest.DataCadastro, opt => opt.MapFrom(_ => DateTime.UtcNow));
            CreateMap<PaAdminUpdateRequestDto, PaAdmin>()
            .ForMember(dest => dest.IdPa, opt => opt.Ignore()) // evita sobrescrever a PK
            .ForMember(dest => dest.Reclamacao, opt => opt.Ignore()) // ignora navegação se não for atualizar
            .ForMember(dest => dest.Usuario, opt => opt.Ignore()) // idem
            .ForMember(dest => dest.Locais, opt => opt.Ignore()); // idem
            CreateMap<PaAdmin, PaAdminResponseDto>()
    .ForMember(dest => dest.UsuarioNome, opt => opt.MapFrom(src => src.Usuario.Pessoa!.Nome))
    .ForMember(dest => dest.NomeLocais, opt => opt.MapFrom(src => src.Locais!.NomeLocalizacao));
            CreateMap<PaAdmin, PaAdminUpdateRequestDto>();
            // DTO -> Entidade
            CreateMap<LocaisRequestDto, Locais>();
            CreateMap<LocaisResponseDto, Locais>();
            CreateMap<Locais, LocaisResponseDto>();
            #endregion


            #region Setores
            // Entidade -> DTO
            CreateMap<Setor, SetoresRequestDto>();
            CreateMap<Setor, SetoresResponseDto>();

            // DTO -> Entidade
            CreateMap<SetoresRequestDto, Setor>();
            CreateMap<SetoresResponseDto, Setor>();
            #endregion
            #region TipoTriagem
            // Entidade -> DTO
            CreateMap<TipoTriagem, TipoTriagemRequestDto>();
            CreateMap<TipoTriagem, TipoTriagemResponseDto>();

            // DTO -> Entidade
            CreateMap<TipoTriagemRequestDto, TipoTriagem>();
            CreateMap<TipoTriagemResponseDto, TipoTriagem>();
            #endregion                       
            #region Triagem
            CreateMap<Triagem, TriagemResponseDto>();
            CreateMap<TriagemRequestDto, Triagem>();
            CreateMap<TriagemUpdateRequestDto, Triagem>();
            CreateMap<Triagem, TriagemUpdateRequestDto>()
            .ForMember(dest => dest.Codigo, opt => opt.MapFrom(src => src.ControleTriagem.Codigo))
            .ForMember(dest => dest.AnoBase, opt => opt.MapFrom(src => src.ControleTriagem.AnoBase));

            CreateMap<PessoaJuridica, PessoaJuridicaResponseDto>();
            CreateMap<TriagemRequestDto, ControleTriagem>();
            CreateMap<ControleTriagem, ControleTriagemResponseDto>();
            // Se precisar do contrário:
            CreateMap<Triagem, TriagemRequestDto>();
            CreateMap<TriagemResponseDto, Triagem>();

            //.ForMember(dest => dest.Reclamante, opt => opt.MapFrom(src => src.Reclamante))
            //.ForMember(dest => dest.Empresa, opt => opt.MapFrom(src => src.Empresa))
            //.ForMember(dest => dest.ControleTriagem, opt => opt.MapFrom(src => src.ControleTriagem))
            //.ForMember(dest => dest.DataChegada, opt => opt.MapFrom(src => src.DataChegada))
            //.ForMember(dest => dest.DataSaida, opt => opt.MapFrom(src => src.DataSaida))
            //.ForMember(dest => dest.Orientacao, opt => opt.MapFrom(src => src.Orientacao))
            //.ForMember(dest => dest.IdPessoa, opt => opt.MapFrom(src => src.IdPessoa))
            //.ForMember(dest => dest.IdEmpresa, opt => opt.MapFrom(src => src.IdEmpresa))
            //.ForMember(dest => dest.IdUsuario, opt => opt.MapFrom(src => src.IdUsuario))
            //.ForMember(dest => dest.IdControleTriagem, opt => opt.MapFrom(src => src.IdControleTriagem));


            #endregion
            #region Sexo
            // Entidade -> DTO
            CreateMap<Sexo, SexoRequestDto>();
            CreateMap<Sexo, SexoResponseDto>();

            // DTO -> Entidade
            CreateMap<SexoRequestDto, Sexo>();
            CreateMap<SexoResponseDto, Sexo>();
            #endregion
            #region Nivel
            // Entidade -> DTO
            CreateMap<Niveis, NivelRequestDto>();
            CreateMap<Niveis, NivelResponseDto>();

            // DTO -> Entidade
            CreateMap<NivelRequestDto, Niveis>();
            CreateMap<NivelResponseDto, Niveis>();
            #endregion
            #region Resultado
            CreateMap<Resultado, ResultadoRequestDto>();
            CreateMap<Resultado, ResultadoResponseDto>();
            CreateMap<ResultadoRequestDto, Resultado>();
            CreateMap<ResultadoResponseDto, Resultado>();
            #endregion
            #region Acordos
            // Entidade -> DTO
            CreateMap<Acordos, AcordosRequestDto>();
            CreateMap<Acordos, AcordosResponseDto>();

            // DTO -> Entidade
            CreateMap<AcordosRequestDto, Acordos>();
            CreateMap<AcordosResponseDto, Acordos>();
            #endregion
            #region PessoaFisica
            CreateMap<PessoaFisica, PessoaFisicaResponseDto>();
            CreateMap<PessoaFisicaRequestDto, PessoaFisica>();
            CreateMap<PessoaFisica, PessoaFisicaRequestDto>(); // ✅ Esta é a linha que faltava
            CreateMap<Endereco, EnderecoResponseDto>(); // 👈 mapeamento automático do Endereco

            CreateMap<PessoaFisicaRequestDto, Endereco>();

            // PessoaFisicaUpdateRequestDto -> PessoaFisica
            CreateMap<PessoaFisicaUpdateRequestDto, PessoaFisica>()
                .ForMember(dest => dest.IdPessoa, opt => opt.Ignore()) // ignora ID (você já tem ele pelo parâmetro)
                .ForMember(dest => dest.Endereco, opt => opt.Ignore()); // mapeado separadamente

            // PessoaFisica -> PessoaFisicaUpdateRequestDto (caso retorne esse DTO depois da edição)
            CreateMap<PessoaFisica, PessoaFisicaUpdateRequestDto>()
                .ForMember(dest => dest.Endereco, opt => opt.MapFrom(src => src.Endereco));

            // EnderecoUpdateDto -> Endereco (se estiver usando um DTO diferente pra edição)


            // Endereço

            #endregion
            #region PessoaJuridica

            CreateMap<PessoaJuridica, PessoaJuridicaResponseDto>();

            CreateMap<PessoaJuridicaRequestDto, PessoaJuridica>();

            // PessoaJuridicaUpdateRequestDto -> PessoaJuridica
            CreateMap<PessoaJuridicaUpdateRequestDto, PessoaJuridica>()
                .ForMember(dest => dest.IdPessoa, opt => opt.Ignore()) // se for controlado externamente
                .ForMember(dest => dest.Endereco, opt => opt.Ignore()) // caso seja atualizado separadamente
             .ForMember(dest => dest.DTCadastro, opt => opt.Ignore())
             .ForMember(dest => dest.Usuario, opt => opt.Ignore());  // IGNORA o mapeamento da navegação

            CreateMap<PessoaJuridica, PessoaJuridicaUpdateRequestDto>()
                .ForMember(dest => dest.Endereco, opt => opt.MapFrom(src => src.Endereco)) // se tiver Endereco no DTO
            .ForMember(dest => dest.Usuario, opt => opt.MapFrom(src => src.Usuario));
            CreateMap<Endereco, EnderecoResponseDto>(); // 👈 mapeamento automático do Endereco
            CreateMap<PessoaJuridicaRequestDto, Endereco>();


            #endregion
            #region Endereco
            CreateMap<EnderecoRequestDto, Endereco>();
            CreateMap<EnderecoResponseDto, Endereco>();

            #endregion
            #region Usuario
            CreateMap<Usuario, UsuarioRequestDto>()
            .ForMember(dest => dest.Pessoa, opt => opt.Ignore()) // Ignora o mapeamento da navegação
                .ForMember(dest => dest.GrupoSetores, opt => opt.MapFrom(src => src.GrupoSetores)) // Mapeia os GrupoAcessos para o DTO
                 .ForMember(dest => dest.GrupoNiveis, opt => opt.MapFrom(src => src.GrupoNiveis));

            CreateMap<UsuarioRequestDto, Usuario>()
            .ForMember(dest => dest.Pessoa, opt => opt.Ignore()); // Ignora o mapeamento da navegação

            CreateMap<Usuario, UsuarioResponseDto>()
             .ForMember(dest => dest.Pessoa, opt => opt.MapFrom(src => src.Pessoa));

            #endregion
            #region UsuarioUpdate
            CreateMap<Usuario, UsuarioUpdateRequestDto>()
                .ForMember(dest => dest.GrupoSetores, opt => opt.MapFrom(src => src.GrupoSetores));

            CreateMap<UsuarioUpdateRequestDto, Usuario>()
                .ForMember(dest => dest.Pessoa, opt => opt.Ignore()) // se necessário
                .ForMember(dest => dest.GrupoSetores, opt => opt.Ignore()); // você atualiza manualmente

            #endregion
            #region GrupoSetores
            CreateMap<GrupoSetores, GrupoSetoresResponseDto>()
     .ForMember(dest => dest.NomeSetor, opt => opt.MapFrom(src => src.Setor.NomeSetor));
            //.ForMember(dest => dest.NomeNivel, opt => opt.MapFrom(src => src.Nivel.NomeNivel));
            CreateMap<GrupoSetoresRequestDto, GrupoSetores>()
    .ForMember(dest => dest.Usuario, opt => opt.Ignore()) // evitar referência circular
    .ForMember(dest => dest.Setor, opt => opt.Ignore());   // evita erro de navegação
                                                           //.ForMember(dest => dest.Nivel, opt => opt.Ignore());  // idem

            CreateMap<GrupoSetores, GrupoSetoresRequestDto>()
                //.ForMember(dest => dest.IdNivel, opt => opt.MapFrom(src => src.IdNivel))
                .ForMember(dest => dest.IdSetor, opt => opt.MapFrom(src => src.IdSetor));

            #endregion
            #region GrupoNiveis
            CreateMap<GrupoNiveis, GrupoNiveisResponseDto>()
     .ForMember(dest => dest.NomeNivel, opt => opt.MapFrom(src => src.Niveis.NomeNivel));
            //.ForMember(dest => dest.NomeNivel, opt => opt.MapFrom(src => src.Nivel.NomeNivel));
            CreateMap<GrupoNiveisRequestDto, GrupoNiveis>()
    .ForMember(dest => dest.Usuario, opt => opt.Ignore()) // evitar referência circular
    .ForMember(dest => dest.Niveis, opt => opt.Ignore());   // evita erro de navegação
                                                            //.ForMember(dest => dest.Nivel, opt => opt.Ignore());  // idem

            CreateMap<GrupoNiveis, GrupoNiveisRequestDto>()
                //.ForMember(dest => dest.IdNivel, opt => opt.MapFrom(src => src.IdNivel))
                .ForMember(dest => dest.IdNivel, opt => opt.MapFrom(src => src.IdNivel));

            #endregion
            #region Reclamacao

            CreateMap<ReclamacaoRequestDto, Reclamacao>();
            CreateMap<ReclamacaoRequestDto, ControleReclamacao>();
            CreateMap<ControleReclamacao, ControleReclamacaoResponseDto>();
            // CreateMap<PessoaFisica, PessoaFisicaResponseDto>();
            CreateMap<PessoaJuridica, PessoaJuridicaResponseDto>();

            CreateMap<GrupoReclamantes, GrupoReclamantesResponseDto>()
                .ForMember(dest => dest.PessoaFisica, opt => opt.MapFrom(src => src.PessoaFisica));

            CreateMap<GrupoReclamadas, GrupoReclamadasResponseDto>()
                .ForMember(dest => dest.PessoaJuridica, opt => opt.MapFrom(src => src.PessoaJuridica));

            // Mapeamento explícito para ControleReclamacao


            // Reclamacao para ReclamacaoResponseDto
            CreateMap<Reclamacao, ReclamacaoResponseDto>();
            //.MaxDepth(3)
            //.PreserveReferences()
            //.ForMember(dest => dest.GrupoReclamantesResponseDto, opt => opt.MapFrom(src => src.GrupoReclamantes))
            //.ForMember(dest => dest.GrupoReclamadasResponseDto, opt => opt.MapFrom(src => src.GrupoReclamadas))
            //.ForMember(dest => dest.ControleReclamacao, opt => opt.MapFrom(src => src.ControleReclamacao));

            CreateMap<ReclamacaoUpdateRequestDto, Reclamacao>()
        .ForMember(dest => dest.GrupoReclamadasAtendimento, opt => opt.Ignore())
        .ForMember(dest => dest.GrupoReclamantesAtendimento, opt => opt.Ignore())
        .ForMember(dest => dest.GrupoRepresentanteAtendimentoFisico, opt => opt.Ignore())
            .ForMember(dest => dest.GrupoRepresentanteAtendimentoJuridico, opt => opt.Ignore())
            .ForMember(dest => dest.GrupoArtigos, opt => opt.Ignore())
        .ForMember(dest => dest.Hora, opt => opt.MapFrom(src => src.Hora)); // OK
            CreateMap<Reclamacao, ReclamacaoUpdateRequestDto>()
                .ForMember(dest => dest.Codigo, opt => opt.MapFrom(src => src.ControleReclamacao != null ? src.ControleReclamacao.Codigo : (int?)null))
    .ForMember(dest => dest.AnoBase, opt => opt.MapFrom(src => src.ControleReclamacao != null ? src.ControleReclamacao.AnoBase : null));
            // .ForMember(dest => dest.Finalizar, opt => opt.MapFrom(src => src.Finalizar.HasValue ? Enum.GetName(typeof(Finalizar), src.Finalizar.Value) : null))
            //.ForMember(dest => dest.Codigo, opt => opt.MapFrom(src => src.ControleReclamacao != null ? src.ControleReclamacao.Codigo : (int?)null))
            //.ForMember(dest => dest.AnoBase, opt => opt.MapFrom(src => src.ControleReclamacao != null ? src.ControleReclamacao.AnoBase : null));

            #endregion
            #region Audiencia

            CreateMap<AudienciaRequestDto, AtaAudiencia>();
            CreateMap<AudienciaRequestDto, ControleAta>();
            CreateMap<AudienciaUpdateRequestDto, AtaAudiencia>()
    .ForMember(dest => dest.Hora, opt => opt.Condition(src => src.Hora != null));
  

            // Mapeamento explícito para ControleReclamacao
            CreateMap<ControleAta, ControleReclamacaoResponseDto>();

            // Reclamacao para ReclamacaoResponseDto
            CreateMap<AtaAudiencia, AudienciaResponseDto>();
          
            CreateMap<AudienciaUpdateRequestDto, AtaAudiencia>()
            .ForMember(dest => dest.IdAta, opt => opt.Ignore());

            CreateMap<AtaAudiencia, AudienciaUpdateRequestDto>();
            CreateMap<AudienciaUpdateResponseDto, AtaAudiencia>();
            CreateMap<AtaAudiencia, AudienciaUpdateResponseDto>()


    .ForMember(dest => dest.Codigo, opt => opt.MapFrom(src => src.ControleAta.Codigo))
    .ForMember(dest => dest.AnoBase, opt => opt.MapFrom(src => src.ControleAta.AnoBase))
    .ForMember(dest => dest.IdUsuario, opt => opt.MapFrom(src => src.IdUsuario))
    .ForMember(dest => dest.DataAtualizacao, opt => opt.MapFrom(src => src.DataAtualizacao))
    .ForMember(dest => dest.NomeAcordo, opt => opt.MapFrom(src => src.Acordos.NomeAcordo))

    // Proteção para Hora inválida
    .ForMember(dest => dest.Hora, opt =>
    {
        opt.PreCondition(src => src.Hora == null || (
            src.Hora.Value.Ticks > TimeSpan.MinValue.Ticks &&
            src.Hora.Value.Ticks < TimeSpan.MaxValue.Ticks
        ));
        opt.MapFrom(src => src.Hora.HasValue ? src.Hora.Value.ToString(@"hh\:mm") : null);
    })

    // Proteção para Prazo inválido
    .ForMember(dest => dest.Prazo, opt =>
    {
        opt.PreCondition(src => src.Prazo == null || (
            src.Prazo.Value.Ticks > DateTime.MinValue.Ticks &&
            src.Prazo.Value.Ticks < DateTime.MaxValue.Ticks
        ));
        opt.MapFrom(src => src.Prazo);
    })

    // Proteção para DataFinal inválida
    .ForMember(dest => dest.DataFinal, opt =>
    {
        opt.PreCondition(src => src.DataFinal == null || (
            src.DataFinal.Value.Ticks > DateTime.MinValue.Ticks &&
            src.DataFinal.Value.Ticks < DateTime.MaxValue.Ticks
        ));
        opt.MapFrom(src => src.DataFinal);
    });




            #endregion
            #region Atendimento

            CreateMap<AtendimentoRequestDto, AtendimentoStatus>();
            CreateMap<AtendimentoRequestDto, ControleAtendimento>();

            CreateMap<AtendimentoRequestDto, Atendimento>();

            // (opcional) Mapear Entidade -> Response DTO
            CreateMap<Atendimento, AtendimentoResponseDto>();
            CreateMap<AtendimentoUpdateRequestDto, Atendimento>()
             .ForMember(dest => dest.Fato, opt => opt.MapFrom(src => src.Fato))
             .ForMember(dest => dest.Protocolo, opt => opt.MapFrom(src => src.Protocolo))
             .ForMember(dest => dest.IdUsuario, opt => opt.MapFrom(src => src.IdUsuario))
             .ForMember(dest => dest.IdAtendimentoStatus, opt => opt.MapFrom(src => src.IdAtendimentoStatus))
             // Ignorar campos que não existem na entidade para evitar erros
            ;

            // Mapear da entidade para DTO (para retorno)
            CreateMap<Atendimento, AtendimentoUpdateRequestDto>()
                  // .ForMember(dest => dest.IdAtendimento, opt => opt.Ignore())
                .ForMember(dest => dest.Fato, opt => opt.MapFrom(src => src.Fato))
                .ForMember(dest => dest.Protocolo, opt => opt.MapFrom(src => src.Protocolo))
                .ForMember(dest => dest.Observacoes, opt => opt.Ignore()) // Observações não está na entidade
                .ForMember(dest => dest.IdUsuario, opt => opt.MapFrom(src => src.IdUsuario))
                .ForMember(dest => dest.IdAtendimentoStatus, opt => opt.MapFrom(src => src.IdAtendimentoStatus))
                // Campos adicionais para mensagem padronizada
                .ForMember(dest => dest.Codigo, opt => opt.MapFrom(src => src.ControleAtendimento != null ? src.ControleAtendimento.Codigo : null))
                .ForMember(dest => dest.AnoBase, opt => opt.MapFrom(src => src.ControleAtendimento != null ? src.ControleAtendimento.AnoBase : null));


            CreateMap<GrupoReclamantesAtendimento, GrupoReclamantesAtendimentoResponseDto>()
                .ForMember(dest => dest.PessoaFisica, opt => opt.MapFrom(src => src.PessoaFisica));

            CreateMap<GrupoReclamadasAtendimento, GrupoReclamadasAtendimentoAResponseDto>()
                .ForMember(dest => dest.PessoaJuridica, opt => opt.MapFrom(src => src.PessoaJuridica));



            // Mapeamento explícito para ControleReclamacao
            CreateMap<ControleAtendimento, ControleAtendimentoResponseDto>();

            // Reclamacao para ReclamacaoResponseDto
            CreateMap<AtendimentoStatus, AtendimentoResponseDto>();
            //.MaxDepth(3)
            //.PreserveReferences()
            //.ForMember(dest => dest.GrupoReclamantesResponseDto, opt => opt.MapFrom(src => src.GrupoReclamantes))
            //.ForMember(dest => dest.GrupoReclamadasResponseDto, opt => opt.MapFrom(src => src.GrupoReclamadas))
            //.ForMember(dest => dest.ControleReclamacao, opt => opt.MapFrom(src => src.ControleReclamacao));

            CreateMap<AtendimentoUpdateRequestDto, AtendimentoStatus>();

            CreateMap<AtendimentoStatus, AtendimentoUpdateRequestDto>();
            #endregion
            #region NotificacaoIntimacao
            CreateMap<NotificacaoIntimacaoRequestDto, NotificacaoIntimacao>();
            CreateMap<NotificacaoIntimacaoRequestDto, ControleNotificacao>();
            // DTO -> Entidade
            CreateMap<NotificacaoIntimacaoUpdateRequestDto, NotificacaoIntimacao>()
                .ForMember(dest => dest.IdNotificacao, opt => opt.Ignore()) // evita sobrescrever PK
                .ForMember(dest => dest.IdReclamacao, opt => opt.Ignore())  // você já seta manualmente
                .ForMember(dest => dest.IdUsuario, opt => opt.Ignore());

            // Entidade -> DTO
            CreateMap<NotificacaoIntimacao, NotificacaoIntimacaoUpdateRequestDto>()
                .ForMember(dest => dest.IdReclamacao, opt => opt.MapFrom(src => src.IdReclamacao))
                .ForMember(dest => dest.IdUsuario, opt => opt.MapFrom(src => src.IdUsuario));
            #endregion
            #region TriagemHistorico
            CreateMap<TriagemHistorico, TriagemHistoricoResponseDto>();
            CreateMap<TriagemHistoricoResponseDto, TriagemHistorico>();
            #endregion
            #region
            CreateMap<ArtigoRequestDto, Artigo>().ReverseMap();
            CreateMap<Artigo, ArtigoResponseDto>().ReverseMap();
            #endregion
            #region Graficos
            CreateMap<ReclamacaoAgrupada, GraficoBarraReclamacaoDto>();
            #endregion
            #region 
            CreateMap<AtendimentoStatus, AtendimentoStatusResponseDto>();

            // Mapeamento de RequestDto -> Entity
            CreateMap<AtendimentoStatusRequestDto, AtendimentoStatus>();
            #endregion
        }
    }
}
