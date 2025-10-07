using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Infra.Data.Mappings
{
    public class ArtigoMap : IEntityTypeConfiguration<Artigo>
    {
        public void Configure(EntityTypeBuilder<Artigo> builder)
        {
            builder.ToTable("ARTIGO");
            builder.HasKey(a => a.IdArtigo);

            builder.Property(a => a.Titulo)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(a => a.Texto)
                 .IsRequired().HasColumnType("VARCHAR(MAX)");

            builder.Property(a => a.SubTitulo).IsRequired()
                   .HasMaxLength(255);


        }

    }
}
