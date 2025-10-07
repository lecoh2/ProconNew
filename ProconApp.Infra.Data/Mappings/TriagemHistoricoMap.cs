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
    public class TriagemHistoricoMap : IEntityTypeConfiguration<TriagemHistorico>
    {
        public void Configure(EntityTypeBuilder<TriagemHistorico> builder)
        {
            builder.ToTable("TRIAGEM_HISTORICO");

            builder.HasKey(t => t.IdHistoricoTriagem);

            builder.Property(t => t.IdHistoricoTriagem)
                .HasColumnName("IDHISTORICOTRIAGEM")
                .IsRequired();

            builder.Property(t => t.IdTriagem)
                .HasColumnName("TRIAGEM_ID")
                .IsRequired();

            builder.Property(t => t.IdUsuario)
                .HasColumnName("USUARIO_ID")
                .IsRequired();

            builder.Property(t => t.IdPessoa)
                .HasColumnName("PESSOA_ID")
                .IsRequired();

            builder.Property(t => t.IdEmpresa)
                .HasColumnName("EMPRESA_ID")
                .IsRequired();
            builder.Property(t => t.IdTipoTriagem)
              .HasColumnName("TIPOTRIAGEM_ID")
              .IsRequired();
            builder.Property(t => t.IdControleTriagem)
              .HasColumnName("CONTROLETRIAGEM_ID")
              .IsRequired();

            builder.Property(t => t.DataAtualizacao)
                .HasColumnName("DATAATUALIZACAO")
                .IsRequired();

            builder.Property(t => t.Orientacao)
                .HasColumnName("ORIENTACAO")
                .HasColumnType("VARCHAR(MAX)")
                .IsRequired();

            builder.Property(t => t.Observacoes)
                .HasColumnName("OBSERVACOES")
                .HasColumnType("VARCHAR(MAX)")
                .IsRequired();

            builder.Property(t => t.DadosAntes)
                .HasColumnName("DADOSANTES")
                .HasColumnType("VARCHAR(MAX)")
                .IsRequired();

            builder.Property(t => t.DadosDepois)
                .HasColumnName("DADOSDEPOIS")
                .HasColumnType("VARCHAR(MAX)")
                .IsRequired();

            // Relacionamento com Triagem
            builder.HasOne(t => t.Triagem)
                .WithMany()
                .HasForeignKey(t => t.IdTriagem)
                .HasConstraintName("FK_TriagemHistorico_Triagem")
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.TipoTriagem)
              .WithMany()
              .HasForeignKey(t => t.IdTipoTriagem)
              .HasConstraintName("FK_TipoTriagemHistorico_Triagem")
              .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.ControleTriagem)
              .WithMany()
              .HasForeignKey(t => t.IdControleTriagem)
              .HasConstraintName("FK_ControleTriagemHistorico_Triagem")
              .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Usuario
            builder.HasOne(t => t.Usuario)
                .WithMany()
                .HasForeignKey(t => t.IdUsuario)
                .HasConstraintName("FK_TriagemHistorico_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Pessoa (Reclamante)
            builder.HasOne(t => t.Reclamante)
                .WithMany()
                .HasForeignKey(t => t.IdPessoa)
                .HasConstraintName("FK_TriagemHistorico_Pessoa")
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Empresa
            builder.HasOne(t => t.Empresa)
                .WithMany()
                .HasForeignKey(t => t.IdEmpresa)
                .HasConstraintName("FK_TriagemHistorico_Empresa")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}