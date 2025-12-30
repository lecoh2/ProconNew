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
    internal class GrupoReclamantesDenunciaMap : IEntityTypeConfiguration<GrupoReclamantesDenuncia>
    {
        public void Configure(EntityTypeBuilder<GrupoReclamantesDenuncia> builder)
        {
            builder.ToTable("GRUPORECLAMANTESDENUNCIA");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Id)
                   .HasColumnName("ID")
                   .IsRequired()
                   .ValueGeneratedOnAdd(); // assume que o banco gera o valor (IDENTITY)
            //builder.HasKey(g => new { g.IdReclamante, g.IdAtendimento });
            builder.Property(gr => gr.IdReclamante).HasColumnName("RECLAMANTE_ID").IsRequired();
            builder.Property(gr => gr.IdDenuncia).HasColumnName("DENUNCIA_ID").IsRequired();
            builder.HasOne(g => g.Denuncia)
                   .WithMany(u => u.GrupoReclamantesDenuncia)
                   .HasForeignKey(g => g.IdDenuncia)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.PessoaFisica)
                   .WithMany(s => s.GrupoReclamantesDenuncia)
                   .HasForeignKey(g => g.IdReclamante)
                   .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(g => g.Nivel)

            // .WithMany(n => n.GrupoAcessos)
            // .HasForeignKey(g => g.IdNivel)
            // .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


