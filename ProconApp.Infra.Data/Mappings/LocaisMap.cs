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
    public class LocaisMap : IEntityTypeConfiguration<Locais>
    {
        public void Configure(EntityTypeBuilder<Locais> builder)
        {
            builder.ToTable("LOCAIS");
            builder.HasKey(n => n.IdLocais);
            builder.Property(n => n.IdLocais).HasColumnName("IDLOCAIS").IsRequired();
            builder.Property(n => n.NomeLocalizacao).HasColumnName("NOMELOCALIZACAO").IsRequired();
           
        }
    }
}
