using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Infra.Data.Mappings
{
    public class GrupoArtigosDenunciaMap : IEntityTypeConfiguration<GrupoArtigosDenuncia>
    {
        public void Configure(EntityTypeBuilder<GrupoArtigosDenuncia> builder)
        {
            builder.ToTable("GRUPOARTIGOSDENUNCIA");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Id)
                .HasColumnName("ID")
                .IsRequired();

            builder.Property(g => g.IdArtigo)
                .HasColumnName("ARTIGO_ID")
                .IsRequired();

            builder.Property(g => g.IdDenuncia)
                .HasColumnName("DENUNCIA_ID")
                .IsRequired();

            // Relacionamento com Artigo
            builder.HasOne(g => g.Artigo)
                .WithMany(a => a.GrupoArtigosDenuncia)
                .HasForeignKey(g => g.IdArtigo)
                .HasConstraintName("FK_GRUPOARTIGOSDENUNCIA_ARTIGO")
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento com Denuncia
            builder.HasOne(g => g.Denuncia)
                .WithMany(d => d.GrupoArtigosDenuncia)
                .HasForeignKey(g => g.IdDenuncia)
                .HasConstraintName("FK_GRUPOARTIGOSDENUNCIA_DENUNCIA")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
