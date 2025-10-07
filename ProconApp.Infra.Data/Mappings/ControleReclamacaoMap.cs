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
    public class ControleReclamacaoMap : IEntityTypeConfiguration<ControleReclamacao>
    {
        public void Configure(EntityTypeBuilder<ControleReclamacao> builder)
        {
            builder.ToTable("CONTROLERECLAMACAO");
            builder.HasKey(n => n.IdControleReclamacao);
            builder.Property(n => n.IdControleReclamacao).HasColumnName("CONTROLERECLAMACAO_ID").IsRequired();
            builder.Property(n => n.Codigo).HasColumnName("CODIGO").IsRequired();
            builder.Property(n => n.AnoBase).HasColumnName("ANOBASE").IsRequired();
            builder.Property(n => n.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        }
    }
}
