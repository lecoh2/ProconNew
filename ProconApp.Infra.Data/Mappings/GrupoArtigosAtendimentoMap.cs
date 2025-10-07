using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;

public class GrupoArtigosAtendimentoMap : IEntityTypeConfiguration<GrupoArtigosAtendimento>
{
    public void Configure(EntityTypeBuilder<GrupoArtigosAtendimento> builder)
    {
        builder.ToTable("GRUPOARTIGOSATENDIMENTO");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
            .HasColumnName("ID")
            .IsRequired();

        builder.Property(g => g.IdArtigo)
            .HasColumnName("ARTIGO_ID")
            .IsRequired();

        builder.Property(g => g.IdAtendimento)
            .HasColumnName("ATENDIMENTO_ID")
            .IsRequired();

        // Relacionamento com Artigo
        builder.HasOne(g => g.Artigo)
            .WithMany(a => a.GrupoArtigosAtendimento) // só se existir ICollection<GrupoArtigosAtendimento> em Artigo
            .HasForeignKey(g => g.IdArtigo)
            .HasConstraintName("FK_GRUPOARTIGOSATENDIMENTO_ARTIGO")
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com Atendimento
        builder.HasOne(g => g.Atendimento)
            .WithMany(a => a.GrupoArtigosAtendimento) // só se existir ICollection<GrupoArtigosAtendimento> em Atendimento
            .HasForeignKey(g => g.IdAtendimento)
            .HasConstraintName("FK_GRUPOARTIGOSATENDIMENTO_ATENDIMENTO")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
