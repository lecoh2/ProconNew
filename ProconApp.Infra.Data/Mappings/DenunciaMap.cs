using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProconApp.Domain.Models.Entities
{
    public class DenunciaMap : IEntityTypeConfiguration<Denuncia>
    {
        public void Configure(EntityTypeBuilder<Denuncia> builder)
        {
            builder.ToTable("DENUNCIA");

            builder.HasKey(p => p.IdDenuncia);

            builder.Property(p => p.IdDenuncia).HasColumnName("IDDENUNCIA").IsRequired();           
            builder.Property(p => p.IdControleDenuncia).HasColumnName("CONTROLEDENUNCIA_ID").IsRequired();
            builder.Property(p => p.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();

            builder.Property(p => p.Denuncia_Fato).HasColumnName("DENUNCA_FATO").IsRequired().HasColumnType("VARCHAR(MAX)").IsRequired();
            builder.Property(p => p.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
            builder.Property(p => p.DataAtualizacao).HasColumnName("DATAATUALIZACAO").IsRequired(false);

            #region Relacionamentos



            // Relacionamento com Usuario
            builder.HasOne(t => t.Usuario)
               .WithMany()
               .HasForeignKey(t => t.IdUsuario)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.ControleDenuncia)
                   .WithMany()
                   .HasForeignKey(t => t.IdControleDenuncia)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.GrupoReclamadasDenuncia)
                   .WithOne(g => g.Denuncia)
                   .HasForeignKey(g => g.IdDenuncia)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.GrupoReclamantesDenuncia)
                   .WithOne(g => g.Denuncia)
                   .HasForeignKey(g => g.IdDenuncia)
                   .OnDelete(DeleteBehavior.Restrict);


            // ✅ Correção aqui: relação 1:N com AtendimentoArtigo
            builder.HasMany(a => a.GrupoArtigosDenuncia)
                   .WithOne(aa => aa.Denuncia)
                   .HasForeignKey(aa => aa.IdDenuncia)
                   .OnDelete(DeleteBehavior.Restrict);


            #endregion
        }
    }
}
