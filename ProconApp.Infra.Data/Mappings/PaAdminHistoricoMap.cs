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
    public class PaAdminHistoricoMap : IEntityTypeConfiguration<PaAdminHistorico>
    {
        public void Configure(EntityTypeBuilder<PaAdminHistorico> builder)
        {
            builder.ToTable("PAADMIN_HISTORICO");
            builder.HasKey(h => h.IdHistoricoPaAdmin);

            builder.Property(h => h.IdHistoricoPaAdmin).HasColumnName("IDHISTORICOPAADMIN").IsRequired();
            builder.Property(h => h.IdPa).HasColumnName("PA_Id").IsRequired();
            builder.Property(h => h.IdReclamacao).HasColumnName("RECLAMACAO_ID").IsRequired();
            builder.Property(h => h.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(h => h.IdLocais).HasColumnName("LOCAIS_ID").IsRequired();
            builder.Property(h => h.DataAlteracao).HasColumnName("DATAALTERACAO").IsRequired();
            builder.Property(h => h.TipoAlteracao).HasColumnName("TIPOALTERACAO").HasColumnType("VARCHAR(50)").IsRequired();
            builder.Property(h => h.Observacoes).HasColumnName("OBSERVACOES").HasColumnType("VARCHAR(255)").IsRequired();
            builder.Property(h => h.DadosAntes).HasColumnName("DADOSANTES").HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(h => h.DadosDepois).HasColumnName("DADOSDEPOIS").HasColumnType("VARCHAR(MAX)").IsRequired();

            builder.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.IdUsuario)
                .HasConstraintName("FK_PaAdminHistorico_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Reclamacao)
                .WithMany()
                .HasForeignKey(h => h.IdReclamacao)
                .HasConstraintName("FK_PaAdminHistorico_Reclamacao")
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(h => h.Locais)
               .WithMany()
               .HasForeignKey(h => h.IdLocais)
               .HasConstraintName("FK_PaAdminHistorico_Locais")
               .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(h => h.PaAdmin)
               .WithMany()
               .HasForeignKey(h => h.IdPa)
               .HasConstraintName("FK_PaAdminHistorico_PaAdmin")
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}