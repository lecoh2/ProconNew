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
    public class PaAdminMap : IEntityTypeConfiguration<PaAdmin>
    {
        public void Configure(EntityTypeBuilder<PaAdmin> builder)
        {
            builder.ToTable("PAADMIN");

            builder.HasKey(p => p.IdPa);
            builder.Property(p => p.IdPa).HasColumnName("PA_ID").IsRequired();
            builder.Property(p => p.PaNumero).HasColumnName("PANUMERO").IsRequired();
            builder.Property(p => p.Ano).HasColumnName("ANO").IsRequired();
            builder.Property(p => p.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(p => p.IdReclamacao).HasColumnName("RECLAMACAO_ID").IsRequired(false);
            builder.Property(p => p.IdLocais).HasColumnName("IDLOCAIS").IsRequired(false);
            builder.Property(p => p.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
            builder.Property(p => p.Status).HasColumnName("STATUS").IsRequired();

            #region Relacionamento
          
            builder.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Reclamacao)
                .WithMany()
                .HasForeignKey(h => h.IdReclamacao)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Locais)
       .WithMany()
       .HasForeignKey(p => p.IdLocais)
       .OnDelete(DeleteBehavior.Restrict);

            #endregion
        }
    }
}
