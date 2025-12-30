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
    public class DenunciaHistoricoMap : IEntityTypeConfiguration<DenunciaHistorico>
    {
        public void Configure(EntityTypeBuilder<DenunciaHistorico> builder)
        {
            builder.ToTable("DENUNCIA_HISTORICO");

            builder.HasKey(t => t.IdHistoricoDenuncia);

            builder.Property(t => t.IdHistoricoDenuncia)
                .HasColumnName("IDHISTORICODENUNCIA")
                .IsRequired();

            builder.Property(t => t.IdDenuncia)
                .HasColumnName("DENUNCIA_ID")
                .IsRequired();

            builder.Property(t => t.IdUsuario)
                .HasColumnName("USUARIO_ID")
                .IsRequired();  

            builder.Property(t => t.DataAtualizacao)
                .HasColumnName("DATAATUALIZACAO")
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
            builder.HasOne(t => t.Denuncia)
                .WithMany()
                .HasForeignKey(t => t.IdDenuncia)
                .HasConstraintName("FK_DenunciaHistorico_Denuncia")
                .OnDelete(DeleteBehavior.Restrict);

   


            // Relacionamento com Usuario
            builder.HasOne(t => t.Usuario)
                .WithMany()
                .HasForeignKey(t => t.IdUsuario)
                .HasConstraintName("FK_DenunciaHistorico_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Pessoa (Reclamante)
           
        }
    }
}