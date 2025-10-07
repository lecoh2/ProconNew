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
    public class SetoresMap : IEntityTypeConfiguration<Setor>

    {
        public void Configure(EntityTypeBuilder<Setor> builder)
        {
            builder.ToTable("SETORES");
            builder.HasKey(s => s.IdSetor);
            builder.Property(s => s.IdSetor).HasColumnName("IDSETOR");
            builder.Property(s => s.NomeSetor).HasColumnName("NOMESETOR").HasMaxLength(255).IsRequired();  

        }
    }
}
