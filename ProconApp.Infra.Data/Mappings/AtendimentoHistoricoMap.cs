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
    public  class AtendimentoHistoricoMap : IEntityTypeConfiguration<AtendimentoHistorico>
    {
            public void Configure(EntityTypeBuilder<AtendimentoHistorico> builder)
        {
            builder.ToTable("ATENDIMENTO_HISTORICO");
            builder.HasKey(h => h.IdHistoricoAtendimento);

            builder.Property(h => h.IdHistoricoAtendimento).HasColumnName("IDHISTORICOATENDIMENTO").IsRequired();
            builder.Property(h => h.IdAtendimento).HasColumnName("ATENDIMENTO_ID").IsRequired();
            builder.Property(h => h.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(h => h.DataAlteracao).HasColumnName("DATAALTERACAO").IsRequired();
            builder.Property(h => h.TipoAlteracao).HasColumnName("TIPOALTERACAO").HasColumnType("VARCHAR(50)").IsRequired();
            builder.Property(h => h.Observacoes).HasColumnName("OBSERVACOES").HasColumnType("VARCHAR(255)").IsRequired();
            builder.Property(h => h.DadosAntes).HasColumnName("DADOSANTES").HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(h => h.DadosDepois).HasColumnName("DADOSDEPOIS").HasColumnType("VARCHAR(MAX)").IsRequired();

            builder.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.IdUsuario)
                .HasConstraintName("FK_AtendimentoHistorico_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Atendimento)
                .WithMany()
                .HasForeignKey(h => h.IdAtendimento)
                .HasConstraintName("FK_AtendimentoHistorico_Atendimento")
                .OnDelete(DeleteBehavior.Restrict);
        }
        }
    }

