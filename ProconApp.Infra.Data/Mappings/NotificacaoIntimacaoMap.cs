using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Mappings
{
    public class NotificacaoIntimacaoMap : IEntityTypeConfiguration<NotificacaoIntimacao>
    {
        public void Configure(EntityTypeBuilder<NotificacaoIntimacao> builder)
        {
            builder.ToTable("NOTIFICACAO");

            builder.HasKey(p => p.IdNotificacao);

            builder.Property(p => p.IdNotificacao).HasColumnName("IDNOTIFICACAO").IsRequired();
            builder.Property(p => p.IdReclamacao).HasColumnName("RECLAMACAO_ID").IsRequired();          
            builder.Property(p => p.IdUsuario).HasColumnName("IDUSUARIO_ID").IsRequired();
            builder.Property(p => p.IdControleNotificacao).HasColumnName("CONTROLENOTIFICACAO_ID").IsRequired();
            builder.Property(p => p.TipoNotificacao).HasColumnName("TIPONOTIFICACAO").IsRequired();
            builder.Property(p => p.Texto).HasColumnName("TEXTO").IsRequired().HasColumnType("VARCHAR(MAX)");
            builder.Property(p => p.NumeroProcesso).HasColumnName("NUMEROPROCESSO").IsRequired();
            builder.Property(p => p.AnoProcesso).HasColumnName("ANOPROCESSO").IsRequired(false);
            builder.Property(p => p.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
            builder.Property(p => p.DataAtualizacao).HasColumnName("DATAATUALIZACAO").IsRequired(false);


            #region Relacionamentos


            builder.HasOne(t => t.Reclamacao)
                   .WithMany()
                   .HasForeignKey(t => t.IdReclamacao)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Usuario)
                   .WithMany()
                   .HasForeignKey(t => t.IdUsuario)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.ControleNotificacao)
                   .WithMany()
                   .HasForeignKey(t => t.IdControleNotificacao)
                   .OnDelete(DeleteBehavior.Restrict);

            #endregion
        }
    }
}
