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
    public class ResultadoMap : IEntityTypeConfiguration<Resultado>
    {
        public void Configure(EntityTypeBuilder<Resultado> builder)
        {
            builder.ToTable("RESULTADO");
            builder.HasKey(n => n.IdResultado);
            builder.Property(n => n.IdResultado).HasColumnName("IDRESULTADO").IsRequired();
            builder.Property(n => n.NomeResultado).HasColumnName("NOMERESULTADO").IsRequired();
        }
    }
}
