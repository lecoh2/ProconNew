using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Infra.Data.Mappings
{
    public class AtaAudienciaMap : IEntityTypeConfiguration<AtaAudiencia>
    {
        public void Configure(EntityTypeBuilder<AtaAudiencia> builder)
        {
            builder.ToTable("ATAAUDIENCIA");

            builder.HasKey(p => p.IdAta);

            builder.Property(p => p.IdAta).HasColumnName("IDATATA").IsRequired();
            builder.Property(p => p.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(p => p.IdControleAta).HasColumnName("CONTROLEATA_ID").IsRequired(false);
            builder.Property(p => p.IdAcordo).HasColumnName("ACORDO_ID").IsRequired();
            builder.Property(p => p.IdSetores).HasColumnName("SETORES_ID").IsRequired().IsRequired(false);
            builder.Property(p => p.IdReclamacao).HasColumnName("RECLAMACAO_ID").IsRequired().IsRequired(false);
            builder.Property(p => p.DataCadastro).HasColumnName("DATACADASTRO").IsRequired(false);
            builder.Property(p => p.DataFinal).HasColumnName("DATAFINAL").IsRequired(false);
            builder.Property(p => p.DataAtualizacao).HasColumnName("DATAATUALIZACAO").IsRequired(false);
            builder.Property(p => p.Fato).HasColumnName("FATO").HasColumnType("VARCHAR(MAX)");
            builder.Property(p => p.Prazo).HasColumnName("PRAZO").IsRequired(false);
            builder.Property(p => p.Dias).HasColumnName("DIAS").IsRequired(false).HasDefaultValue(1);
            builder.Property(p => p.Hora).HasColumnName("HORA").HasColumnType("TIME").IsRequired(false);
            #region Relacionamentos

            builder.HasOne(t => t.Usuario)
                   .WithMany()
                   .HasForeignKey(t => t.IdUsuario)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.Reclamacao)
                   .WithMany()
                   .HasForeignKey(t => t.IdReclamacao)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.ControleAta)
                   .WithMany()
                   .HasForeignKey(t => t.IdControleAta)
                   .OnDelete(DeleteBehavior.Restrict);

            //builder.HasMany(r => r.GrupoReclamadas)
            //       .WithOne(g => g.AtaAudiencia)
            //       .HasForeignKey(g => g.IdReclamacao)
            //       .OnDelete(DeleteBehavior.Restrict);

            //builder.HasMany(r => r.GrupoReclamantes)
            //       .WithOne(g => g.AtaAudiencia)
            //       .HasForeignKey(g => g.IdReclamacao)
            //       .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(a => a.Acordos)
                .WithMany()
                .HasForeignKey(t => t.IdAcordo)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.Setor)
                .WithMany()
                .HasForeignKey(t => t.IdSetores)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion
        }
    }
}
