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
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("USUARIOS");

            builder.HasKey(u => u.IdUsuario);
            builder.Property(u => u.IdUsuario).HasColumnName("IDUSUARIO");                    
            builder.Property(u => u.Login).HasColumnName("LOGIN");
            builder.Property(u => u.Senha).HasColumnName("SENHA");
            builder.Property(u => u.DataCadastro).HasColumnName("DATACADASTRO");
            builder.Property(u => u.DataAtualizacao).HasColumnName("DATAATUALIZACAO");          
            builder.Property(u => u.Status).HasColumnName("STATUS");
            builder.Property(u => u.IdPessoa).HasColumnName("PESSOA_ID").IsRequired();

            #region Relacionamento com Pessoa
            builder.HasOne(u => u.Pessoa)
                   .WithOne(p => p.Usuario)
                   .HasForeignKey<Usuario>(u => u.IdPessoa)
                   .OnDelete(DeleteBehavior.Restrict); // Garantir que o relacionamento é restrito
            #endregion
        }
    }
}
