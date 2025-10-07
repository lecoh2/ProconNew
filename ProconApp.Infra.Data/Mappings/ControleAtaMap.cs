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
   public class ControleAtaMap : IEntityTypeConfiguration<ControleAta>
    {
        public void Configure(EntityTypeBuilder<ControleAta> builder)
        {
            builder.ToTable("CONTROLEATA");
            builder.HasKey(n => n.IdControleAta);
            builder.Property(n => n.IdControleAta).HasColumnName("CONTROLEATA_ID").IsRequired();
            builder.Property(n => n.Codigo).HasColumnName("CODIGO").IsRequired();
            builder.Property(n => n.AnoBase).HasColumnName("ANOBASE").IsRequired();
            builder.Property(n => n.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        }
    }
}
