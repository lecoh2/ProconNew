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
    public class ReclamacaoHistoricoMap : IEntityTypeConfiguration<ReclamacaoHistorico>
    {
        public void Configure(EntityTypeBuilder<ReclamacaoHistorico> builder)
        {
            builder.ToTable("RECLAMACAO_HISTORICO");
            builder.HasKey(h => h.IdHistoricoReclamacao);

            builder.Property(h => h.IdHistoricoReclamacao).HasColumnName("IDHISTORICORECLAMACAO").IsRequired();
            builder.Property(h => h.IdReclamacao).HasColumnName("RECLAMACAO_ID").IsRequired();
            builder.Property(h => h.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(h => h.DataAlteracao).HasColumnName("DATAALTERACAO").IsRequired();
            builder.Property(h => h.TipoAlteracao).HasColumnName("TIPOALTERACAO").HasColumnType("VARCHAR(50)").IsRequired();
            builder.Property(h => h.Observacoes).HasColumnName("OBSERVACOES").HasColumnType("VARCHAR(255)").IsRequired();
            builder.Property(h => h.DadosAntes).HasColumnName("DADOSANTES").HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(h => h.DadosDepois).HasColumnName("DADOSDEPOIS").HasColumnType("VARCHAR(MAX)").IsRequired();

            builder.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.IdUsuario)
                .HasConstraintName("FK_ReclamacaoHistorico_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Reclamacao)
                .WithMany()
                .HasForeignKey(h => h.IdReclamacao)
                .HasConstraintName("FK_ReclamacaoHistorico_Reclamacao")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}