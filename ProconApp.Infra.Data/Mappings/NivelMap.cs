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
    public class NivelMap : IEntityTypeConfiguration<Niveis>
    {
        public void Configure(EntityTypeBuilder<Niveis> builder)
        {
            builder.ToTable("NIVEL");
            builder.HasKey(n => n.IdNivel);
            builder.Property(n => n.IdNivel).HasColumnName("IDNIVEL").IsRequired();
            builder.Property(n => n.NomeNivel).HasColumnName("NOMENIVEL").IsRequired();
           // builder.Property(n => n.Status).HasColumnName("STATUS").IsRequired();
        }
    }
}

