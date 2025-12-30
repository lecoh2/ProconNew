using System.Collections.Generic;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Repositories;

namespace ProconApp.Infra.Data.Contexts
{
    public class SqlServerContext : DbContext
    {
        public SqlServerContext(DbContextOptions<SqlServerContext> options) : base(options)
        {

        }
        public DbSet<LoginHistory> LoginHistory { get; set; }
        public DbSet<FailedLoginAttempt> FailedLoginAttempt { get; set; }
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Setor> Setor{ get; set; }
        public DbSet<Niveis> Niveis{ get; set; }
        public DbSet<GrupoArtigosDenuncia> GrupoArtigosDenuncia { get; set; }
        public DbSet<GrupoReclamadasDenuncia> GrupoReclamadasDenuncia { get; set; }
        public DbSet<GrupoReclamantesDenuncia> GrupoReclamantesDenuncia { get; set; }
        public DbSet<ControleDenuncia> ControleDenuncia { get; set; }
        public DbSet<ControleReclamacao> ControleReclamacao { get; set; }
        public DbSet<ControleAtendimento> ControleAtendimento { get; set; }
        public DbSet<ControleNotificacao> ControleNotificaoIntimacao { get; set; }
        public DbSet<ControleAta> ControleAta { get; set; }
    
        public DbSet<Denuncia> Denuncia { get; set; }
        public DbSet<Reclamacao> Reclamacao { get; set; }
        public DbSet<AtaAudiencia> AtaAudiencia { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<PessoaFisica> PessoasFisicas { get; set; }
        public DbSet<PessoaJuridica> PessoasJuridicas { get; set; }
        public DbSet<Sexo> Sexos { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<GrupoReclamadas> GrupoReclamadas { get; set; }
        public DbSet<GrupoSetores> GrupoSetores { get; set; }
        public DbSet<GrupoNiveis> GrupoNiveis{ get; set; }
        public DbSet<GrupoReclamantes> GrupoReclamantes { get; set; }
        public DbSet<GrupoReclamantesPJ> GrupoReclamantesPJ { get; set; }
        
        public DbSet<GrupoReclamadasAtendimento> GrupoReclamadasAtendimento { get; set; }
        public DbSet<GrupoRepresentanteAtendimentoFisico> GrupoRepresentanteFisicaAtendimento { get; set; }
        public DbSet<GrupoReclamantesAtendimento> GrupoReclamantesAtendimento { get; set; }
        public DbSet<GrupoReclamantesAtendimentoPJ> GrupoReclamantesAtendimentoPJ { get; set; }
        public DbSet<GrupoRepresentanteAtendimentoJuridico> GrupoRepresentanteJuridicoAtendimento { get; set; }
        public DbSet<Atendimento> Atendimento { get; set; }
        public DbSet<NotificacaoIntimacao> NotificacaoIntimacao { get; set; }
   
        public DbSet<PessoaHistorico> PessoaHistorico { get; set; }
        public DbSet<ReclamacaoHistorico> ReclamacaoHistorico { get; set; }
        public DbSet<AtaAudienciaHistorico> AtaAudienciaHistorico { get; set; }
        public DbSet<Artigo> Artigo { get; set; }
        public DbSet<PaAdmin> PaAdmin { get; set; }
        public DbSet<Locais> Locais { get; set; }
        public DbSet<AtendimentoStatus> AtendimentoStatus { get; set; }
        public DbSet<GrupoArtigosAtendimento> GrupoArtigosAtendimento { get; set; }
        public DbSet<GrupoRepresentanteAtendimentoJuridico> GrupoRepresentanteAtendimentoJuridico { get; set; }
        public DbSet<GrupoRepresentanteAtendimentoFisico> GrupoRepresentanteAtendimentoFisico { get; set; }
      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Adiciona todas as classes de mapeamento do Fluent API
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Definindo as configurações default para os campos das entidades
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entity.GetProperties())
                {
                    // Definir o nome dos campos das tabelas em caixa alta
                    property.SetColumnName(property.Name.ToUpper());

                    // Configurações default para campos do tipo string
                    if (property.ClrType == typeof(string))
                    {
                        property.SetIsUnicode(false); // campo do tipo varchar
                        property.SetMaxLength(250); // tamanho máximo de caracteres
                        property.IsNullable = false; // campo obrigatório (NOT NULL)

                    }

                    // Configurações default para campos do tipo decimal
                    else if (property.ClrType == typeof(decimal?))
                    {
                        property.SetColumnType("decimal(10,2)");
                    }
                }
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}
