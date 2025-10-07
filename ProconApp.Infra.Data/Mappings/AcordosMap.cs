using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Infra.Data.Mappings
{
    public class AcordosMap : IEntityTypeConfiguration<Acordos>
    {
        public void Configure(EntityTypeBuilder<Acordos> builder)
        {
            builder.ToTable("ACORDOS");
            builder.HasKey(n => n.IdAcordo);
            builder.Property(n => n.IdAcordo).HasColumnName("IDACORDO").IsRequired();
            builder.Property(n => n.NomeAcordo).HasColumnName("NOMEACORDO").IsRequired();
        }
    }
}
