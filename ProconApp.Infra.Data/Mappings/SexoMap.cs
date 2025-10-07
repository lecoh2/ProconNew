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
    public class SexoMap : IEntityTypeConfiguration<Sexo>
    {
        public void Configure(EntityTypeBuilder<Sexo> builder)
        {
            builder.ToTable("SEXO");
            builder.HasKey(s => s.IdSexo);
            builder.Property(s => s.IdSexo).HasColumnName("IDSEXO");
            builder.Property(s => s.NomeSexo).HasColumnName("NOMESEXO").HasMaxLength(100).IsRequired();
            builder.HasIndex(s => s.NomeSexo).IsUnique();
        }
    }
}
