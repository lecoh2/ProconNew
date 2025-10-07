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
    public class GrupoRepresentanteAtendimentoJuridicoMap : IEntityTypeConfiguration<GrupoRepresentanteAtendimentoJuridico>
    {
        public void Configure(EntityTypeBuilder<GrupoRepresentanteAtendimentoJuridico> builder)
        {
            builder.ToTable("GRUPOREPRESENTANTEATENDIMENTOJURIDICO");
            // Chave primária simples
            builder.HasKey(g => g.Id);

            builder.Property(g => g.Id)
                   .HasColumnName("ID")
                   .IsRequired()
                   .ValueGeneratedOnAdd(); // assume que o banco gera o valor (IDENTITY)
            //builder.HasKey(g => new { g.IdReclamada, g.IdReclamacao });
            builder.Property(gr => gr.IdReclamada).HasColumnName("RECLAMADA_ID").IsRequired();
            builder.Property(gr => gr.IdAtendimento).HasColumnName("ATENDIMENTO_ID").IsRequired();

            builder.HasOne(g => g.Atendimento)
                   .WithMany(r => r.GrupoRepresentanteAtendimentoJuridico)
                   .HasForeignKey(g => g.IdAtendimento)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.PessoaJuridica)
                   .WithMany(pj => pj.GrupoRepresentanteAtendimentoJuridico)
                   .HasForeignKey(g => g.IdReclamada)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}