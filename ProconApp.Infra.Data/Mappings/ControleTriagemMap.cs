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
    public class ControleTriagemMap : IEntityTypeConfiguration<ControleTriagem>
    {
        public void Configure(EntityTypeBuilder<ControleTriagem> builder)
        {
            builder.ToTable("CONTROLETRIAGEM");
            builder.HasKey(n => n.IdControleTriagem);
            builder.Property(n => n.IdControleTriagem).HasColumnName("IDCONTROLETRIAGEM").IsRequired();
            builder.Property(n => n.Codigo).HasColumnName("CODIGO").IsRequired();
            builder.Property(n => n.AnoBase).HasColumnName("ANOBASE").IsRequired();
            builder.Property(n => n.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        }
    }
}
