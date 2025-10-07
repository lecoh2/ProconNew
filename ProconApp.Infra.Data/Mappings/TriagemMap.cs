using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProconApp.Domain.Models.Entities
{
    public class TriagemMap : IEntityTypeConfiguration<Triagem>
    {
        public void Configure(EntityTypeBuilder<Triagem> builder)
        {
            builder.ToTable("TRIAGEM");

            builder.HasKey(p => p.IdTriagem);

            builder.Property(p => p.IdTriagem).HasColumnName("IDTRIAGEM").IsRequired();
            builder.Property(p => p.DataChegada).HasColumnName("DATAGHEGADA").IsRequired();
            builder.Property(p => p.DataSaida).HasColumnName("DATASAIDA");
            builder.Property(p => p.DataAtualizacao).HasColumnName("DATAATUALIZACAO");
            builder.Property(p => p.IdTipoTriagem).HasColumnName("TIPOTRIAGEM_ID").IsRequired();
            builder.Property(p => p.Orientacao).HasColumnName("ORIENTACAO").IsRequired().HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(p => p.IdControleTriagem).HasColumnName("CONTROLETRIAGEM_ID").IsRequired();
            builder.Property(p => p.IdPessoa).HasColumnName("PESOA_ID").IsRequired();
            builder.Property(p => p.IdEmpresa).HasColumnName("EMPRESA_ID").IsRequired();
            builder.Property(p => p.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();

            #region Relacionamentos

            // Relacionamento com Reclamante (PessoaFisica)
            builder.HasOne(t => t.Reclamante)
                   .WithMany()
                   .HasForeignKey(t => t.IdPessoa)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Empresa (PessoaJuridica)
            builder.HasOne(t => t.Empresa)
                   .WithMany()
                   .HasForeignKey(t => t.IdEmpresa)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Usuario
            builder.HasOne(t => t.Usuario)
                   .WithMany()
                   .HasForeignKey(t => t.IdUsuario)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com ControleTriagem
            builder.HasOne(t => t.ControleTriagem)
                   .WithMany()
                   .HasForeignKey(t => t.IdControleTriagem)
                   .OnDelete(DeleteBehavior.Restrict);
         

            #endregion
        }
    }
}
