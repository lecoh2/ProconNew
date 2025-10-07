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
    public class GrupoReclamandasAtendimentoMap : IEntityTypeConfiguration<GrupoReclamadasAtendimento>
    {
        public void Configure(EntityTypeBuilder<GrupoReclamadasAtendimento> builder)
        {
            builder.ToTable("GRUPORECLAMADASATENDIMENTO");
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
                   .WithMany(r => r.GrupoReclamadasAtendimento)
                   .HasForeignKey(g => g.IdAtendimento)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.PessoaJuridica)
                   .WithMany(pj => pj.GrupoReclamadasAtendimento)
                   .HasForeignKey(g => g.IdReclamada)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
