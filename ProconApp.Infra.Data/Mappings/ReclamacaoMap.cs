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
    public class ReclamacaoMap : IEntityTypeConfiguration<Reclamacao>
    {
        public void Configure(EntityTypeBuilder<Reclamacao> builder)
        {
            builder.ToTable("RECLAMACAO");

            builder.HasKey(p => p.IdReclamacao);

            builder.Property(p => p.IdReclamacao).HasColumnName("IDRECLAMACAO").IsRequired();
            builder.Property(p => p.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
            builder.Property(p => p.IdControleReclamacao).HasColumnName("CONTROLERECLAMACAO_ID").IsRequired(false);
            builder.Property(p => p.IdAtendimento).HasColumnName("ATENDIMENTO_ID").IsRequired(false);
            builder.Property(p => p.Descricao).HasColumnName("DESCRICAO").IsRequired().HasColumnType("VARCHAR(MAX)"); 
            builder.Property(p => p.DataReclamacao).HasColumnName("DATARECLAMACAO").IsRequired().IsRequired(false); ;
            builder.Property(p => p.DataAtualizacao).HasColumnName("DATAATUALIZACAO").IsRequired(false);
            builder.Property(p => p.DataAudiencia).HasColumnName("DATAAUDIENCIA").HasColumnType("DATE").IsRequired(false);
            builder.Property(p => p.Hora).HasColumnName("HORA").HasColumnType("TIME").IsRequired(false);
            builder.Property(p => p.Finalizar).HasColumnName("FINALIZAR").IsRequired(false);

            #region Relacionamentos

            builder.HasOne(t => t.Usuario)
                   .WithMany()
                   .HasForeignKey(t => t.IdUsuario)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.ControleReclamacao)
                   .WithMany()
                   .HasForeignKey(t => t.IdControleReclamacao)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(t => t.Atendimento)
                .WithMany()
                .HasForeignKey(t => t.IdAtendimento)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion
        }
    }

}

