using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;

public class AtendimentoMap : IEntityTypeConfiguration<Atendimento>
{
    public void Configure(EntityTypeBuilder<Atendimento> builder)
    {
        builder.ToTable("ATENDIMENTO");

        builder.HasKey(p => p.IdAtendimento);

        builder.Property(p => p.IdAtendimento).HasColumnName("IDATENDIMENTO").IsRequired();
        builder.Property(p => p.IdUsuario).HasColumnName("USUARIO_ID").IsRequired();
        builder.Property(p => p.IdControleAtendimento).HasColumnName("CONTROLEATENDIMENTO_ID").IsRequired();
        builder.Property(p => p.Fato).HasColumnName("FATO").IsRequired().HasColumnType("VARCHAR(MAX)");
        builder.Property(p => p.DataCadastro).HasColumnName("DATACADASTRO").IsRequired();
        builder.Property(p => p.DataAtualizacao).HasColumnName("DATAATUALIZACAO").IsRequired(false);
        builder.Property(p => p.Prazo).HasColumnName("PRAZO").IsRequired(false);
        builder.Property(p => p.Protocolo).HasColumnName("PROTOCOLO").IsRequired(false);
        builder.Property(p => p.IdAtendimentoStatus).HasColumnName("ATENDIMENTOSTATUS_ID").IsRequired();

        #region Relacionamentos

        builder.HasOne(t => t.Usuario)
               .WithMany()
               .HasForeignKey(t => t.IdUsuario)
               .OnDelete(DeleteBehavior.Restrict);    

        builder.HasOne(t => t.ControleAtendimento)
               .WithMany()
               .HasForeignKey(t => t.IdControleAtendimento)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.GrupoReclamadasAtendimento)
               .WithOne(g => g.Atendimento)
               .HasForeignKey(g => g.IdAtendimento)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.GrupoReclamantesAtendimento)
               .WithOne(g => g.Atendimento)
               .HasForeignKey(g => g.IdAtendimento)
               .OnDelete(DeleteBehavior.Restrict);

        // ✅ Correção aqui: relação 1:N com AtendimentoArtigo
        builder.HasMany(a => a.GrupoArtigosAtendimento)
               .WithOne(aa => aa.Atendimento)
               .HasForeignKey(aa => aa.IdAtendimento)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.AtendimentoStatus)
         .WithMany()
         .HasForeignKey(t => t.IdAtendimentoStatus);

        #endregion
    }
}
