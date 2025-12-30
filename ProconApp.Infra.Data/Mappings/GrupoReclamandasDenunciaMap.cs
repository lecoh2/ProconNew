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
    public class GrupoReclamandasDenunciaMap : IEntityTypeConfiguration<GrupoReclamadasDenuncia>
    {
        public void Configure(EntityTypeBuilder<GrupoReclamadasDenuncia> builder)
        {
            builder.ToTable("GRUPORECLAMADASDENUNCIA");
            // Chave primária simples
            builder.HasKey(g => g.Id);

            builder.Property(g => g.Id)
                   .HasColumnName("ID")
                   .IsRequired()
                   .ValueGeneratedOnAdd(); // assume que o banco gera o valor (IDENTITY)
            //builder.HasKey(g => new { g.IdReclamada, g.IdReclamacao });
            builder.Property(gr => gr.IdReclamada).HasColumnName("RECLAMADA_ID").IsRequired();
            builder.Property(gr => gr.IdDenuncia).HasColumnName("DENUNCIA_ID").IsRequired();

            builder.HasOne(g => g.Denuncia)
                   .WithMany(r => r.GrupoReclamadasDenuncia)
                   .HasForeignKey(g => g.IdDenuncia)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.PessoaJuridica)
                   .WithMany(pj => pj.GrupoReclamadasDenuncia)
                   .HasForeignKey(g => g.IdReclamada)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}