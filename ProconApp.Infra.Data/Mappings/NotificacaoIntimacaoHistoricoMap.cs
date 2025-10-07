using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Mappings
{
    public class NotificacaoIntimacaoHistoricoMap : IEntityTypeConfiguration<NotificacaoIntimacaoHistorico>
    {
        public void Configure(EntityTypeBuilder<NotificacaoIntimacaoHistorico> builder)
        {
            builder.ToTable("NOTIFICAOINTIMACAO_HISTORICO");
            builder.HasKey(h => h.IdHistoricoNotificacaoIntimacao);

            builder.Property(h => h.IdHistoricoNotificacaoIntimacao).HasColumnName("NOTIFICACAOINTIMACAOHISTORICO_ID").IsRequired();
            builder.Property(h => h.IdNotificacao).HasColumnName("NOTICICACAO_ID").IsRequired();
            builder.Property(h => h.IdReclamacao).HasColumnName("RECLAMACAO_ID").IsRequired();
            builder.Property(h => h.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(h => h.IdControleNotificacao).HasColumnName("CONTROLENOTIFICACAO_ID").IsRequired();
            builder.Property(h => h.DataAlteracao).HasColumnName("DATAALTERACAO").IsRequired();
            builder.Property(h => h.TipoAlteracao).HasColumnName("TIPOALTERACAO").HasColumnType("VARCHAR(50)").IsRequired();
            builder.Property(h => h.Observacoes).HasColumnName("OBSERVACOES").HasColumnType("VARCHAR(255)").IsRequired();
            builder.Property(h => h.DadosAntes).HasColumnName("DADOSANTES").HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(h => h.DadosDepois).HasColumnName("DADOSDEPOIS").HasColumnType("VARCHAR(MAX)").IsRequired();

            builder.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.IdUsuario)
                .HasConstraintName("FK_NotificacaoIntimacaoHistorico_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Reclamacao)
                .WithMany()
                .HasForeignKey(h => h.IdReclamacao)
                .HasConstraintName("FK_NotificaoIntimacaoHistorico_Reclamacao")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.ControleNotificacao)
               .WithMany()
               .HasForeignKey(h => h.IdControleNotificacao)
               .HasConstraintName("FK_NotificacaoIntimacaoHistorico_ControleNotificacao")
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


