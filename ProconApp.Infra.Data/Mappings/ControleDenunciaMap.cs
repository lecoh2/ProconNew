using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Mappings
{
    public class ControleDenunciaMap : IEntityTypeConfiguration<ControleDenuncia>
    {
        public void Configure(EntityTypeBuilder<ControleDenuncia> builder)
        {
            builder.ToTable("CONTROLEDENUNCIA");
            builder.HasKey(n => n.IdControleDenuncia);
            builder.Property(n => n.IdControleDenuncia).HasColumnName("IDCONTROLEDENUNCIA").IsRequired();
            builder.Property(n => n.Codigo).HasColumnName("CODIGO").IsRequired();
            builder.Property(n => n.AnoBase).HasColumnName("ANOBASE").IsRequired();
            builder.Property(n => n.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        }
    }
}
