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
    public class GrupoRepresentanteAtendimentoFisicoMap : IEntityTypeConfiguration<GrupoRepresentanteAtendimentoFisico>
    {
        public void Configure(EntityTypeBuilder<GrupoRepresentanteAtendimentoFisico> builder)
        {
            builder.ToTable("GRUPORECLAMANTESATENDIMENTOFISICO");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Id)
                   .HasColumnName("ID")
                   .IsRequired()
                   .ValueGeneratedOnAdd(); // assume que o banco gera o valor (IDENTITY)
            //builder.HasKey(g => new { g.IdReclamante, g.IdAtendimento });
            builder.Property(gr => gr.IdReclamante).HasColumnName("RECLAMANTE_ID").IsRequired();
            builder.Property(gr => gr.IdAtendimento).HasColumnName("ATENDIMENTO_ID").IsRequired();

            builder.HasOne(g => g.Atendimento)
                   .WithMany(u => u.GrupoRepresentanteAtendimentoFisico)
                   .HasForeignKey(g => g.IdAtendimento)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.PessoaFisica)
                   .WithMany(s => s.GrupoRepresentanteAtendimentoFisico)
                   .HasForeignKey(g => g.IdReclamante)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}