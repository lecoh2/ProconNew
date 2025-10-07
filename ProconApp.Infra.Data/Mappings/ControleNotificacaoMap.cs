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
    public  class ControleNotificacaoMap : IEntityTypeConfiguration<ControleNotificacao>
    {
        public void Configure(EntityTypeBuilder<ControleNotificacao> builder)
        {
            builder.ToTable("CONTROLENOTIFICACAO");
            builder.HasKey(n => n.IdControleNotificacao);
            builder.Property(n => n.IdControleNotificacao).HasColumnName("CONTROLENOTIFICACAO_ID").IsRequired();
            builder.Property(n => n.Codigo).HasColumnName("CODIGO").IsRequired();
            builder.Property(n => n.AnoBase).HasColumnName("ANOBASE").IsRequired();
            builder.Property(n => n.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        }
    }
}
