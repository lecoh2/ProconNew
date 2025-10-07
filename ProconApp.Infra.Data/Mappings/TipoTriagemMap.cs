using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Infra.Data.Mappings
{
    public class TipoTriagemMap : IEntityTypeConfiguration<TipoTriagem>
    {
        public void Configure(EntityTypeBuilder<TipoTriagem> builder)
        {
            builder.ToTable("TIPOTRIAGEM");

            builder.HasKey(p => p.IdTipoTriagem);
            builder.Property(p => p.IdTipoTriagem).HasColumnName("IDTIPOTRIAGEM").IsRequired();
            builder.Property(p => p.NomeTipoTriagem).HasColumnName("NOMETIPOTRIAGEM").IsRequired();
            builder.Property(p => p.Status).HasColumnName("STATUS");



            #region Relacionamento
            builder.HasMany(t => t.Triagem)
                   .WithOne(tr => tr.TipoTriagem)
                   .HasForeignKey(tr => tr.IdTipoTriagem)
                   .OnDelete(DeleteBehavior.Restrict);
            #endregion

        }
    }
}
