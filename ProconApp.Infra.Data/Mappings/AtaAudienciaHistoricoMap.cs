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
    public class AtaAudienciaHistoricoMap : IEntityTypeConfiguration<AtaAudienciaHistorico>
    {
        public void Configure(EntityTypeBuilder<AtaAudienciaHistorico> builder)
        {
            builder.ToTable("ATAAUDIENCIAHISTORICO");

            builder.HasKey(h => h.IdHistoricoAta);

            builder.Property(h => h.IdHistoricoAta).HasColumnName("IDHISTORICOATA").IsRequired();
            builder.Property(h => h.IdAta).HasColumnName("IDATA").IsRequired();
            builder.Property(h => h.IdUsuario).HasColumnName("IDUSUARIO").IsRequired();
            builder.Property(h => h.IdAcordo).HasColumnName("IDACORDO").IsRequired();
            builder.Property(h => h.DataAlteracao).HasColumnName("DATAALTERACAO").IsRequired();
            builder.Property(h => h.TipoAlteracao).HasColumnName("TIPOALTERACAO").HasMaxLength(100).IsRequired();
            builder.Property(h => h.Observacoes).HasColumnName("OBSERVACOES").IsRequired();
            builder.Property(h => h.DadosAntes).HasColumnName("DADOSANTES").HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(h => h.DadosDepois).HasColumnName("DADOSDEPOIS").HasColumnType("VARCHAR(MAX)").IsRequired();

            builder.HasOne(h => h.AtaAudiencia)
                   .WithMany() // Sem coleção na AtaAudiencia
                   .HasForeignKey(h => h.IdAta)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Usuario)
                   .WithMany()
                   .HasForeignKey(h => h.IdUsuario)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(h => h.Acordo)
                  .WithMany()
                  .HasForeignKey(h => h.IdAcordo)
                  .OnDelete(DeleteBehavior.Restrict);
        }

    }
}


