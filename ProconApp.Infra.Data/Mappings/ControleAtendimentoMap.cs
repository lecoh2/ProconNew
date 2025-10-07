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
    public class ControleAtendimentoMap : IEntityTypeConfiguration<ControleAtendimento>
    {
        public void Configure(EntityTypeBuilder<ControleAtendimento> builder)
        {
            builder.ToTable("CONTROLEATENDIMENTO");
            builder.HasKey(n => n.IdControleAtendimento);
            builder.Property(n => n.IdControleAtendimento).HasColumnName("CONTROLEATENDIMENTO_ID").IsRequired();
            builder.Property(n => n.Codigo).HasColumnName("CODIGO").IsRequired();
            builder.Property(n => n.AnoBase).HasColumnName("ANOBASE").IsRequired();
            builder.Property(n => n.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        }
    }
}

