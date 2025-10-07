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
    public class AtendimentoStatusMap : IEntityTypeConfiguration<AtendimentoStatus>
    {
        public void Configure(EntityTypeBuilder<AtendimentoStatus> builder)
        {
            builder.ToTable("ATENDIMENTOSTATOS");
            builder.HasKey(n => n.IdAtendimentoStatus);
            builder.Property(n => n.IdAtendimentoStatus).HasColumnName("IDATENDIMENTOSTATUS").IsRequired();
            builder.Property(n => n.NomeStatus).HasColumnName("NOMESTATUS").IsRequired();
        }
    }
}
