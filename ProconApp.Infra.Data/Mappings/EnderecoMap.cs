using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProconApp.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Mappings
{
    public class EnderecoMap : IEntityTypeConfiguration<Endereco>
    {
        public void Configure(EntityTypeBuilder<Endereco> builder)
        {

            builder.ToTable("ENDERECO");

            builder.HasKey(e => e.IdEndereco);

            builder.Property(e => e.IdEndereco)
                .HasColumnName("IDENDERECO")
                .IsRequired();
            builder.Property(e => e.Logradouro).HasColumnName("LOGRADOURO");
            builder.Property(e => e.Numero).HasColumnName("NUMERO");
            builder.Property(e => e.Complemento)
    .HasColumnName("COMPLEMENTO")
    .HasMaxLength(250)
    .IsRequired(false); // <- ESSENCIAL
            builder.Property(e => e.Bairro).HasColumnName("BAIRRO");
            builder.Property(e => e.Cep).HasColumnName("CEP");
            builder.Property(e => e.Localidade).HasColumnName("LOCALIDADE").HasMaxLength(100).IsRequired();
            builder.Property(e => e.Uf).HasColumnName("UF").HasMaxLength(2).IsRequired();
            builder.Property(e => e.IdPessoa).HasColumnName("PESSOA_ID").IsRequired();

            #region Relacionamentos
            builder.HasOne(e => e.Pessoa)
                .WithOne(p => p.Endereco)
                .HasForeignKey<Endereco>(e => e.IdPessoa)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }

    }
}
