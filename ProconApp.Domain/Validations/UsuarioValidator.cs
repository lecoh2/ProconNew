using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Domain.Validations
{
    /// <summary>
    /// Classe para validação dos dados do usuário
    /// </summary>
    public class UsuarioValidator : AbstractValidator<Usuario>
    {
        public UsuarioValidator()
        {
            RuleFor(u => u.IdUsuario).NotEmpty().WithMessage("O id do usuário é obrigatório");
            RuleFor(u => u.Login).NotEmpty().WithMessage("O login do usuário é obrigatório").Length(4, 100)
                .WithMessage("Informe um login entre 4 a 100 caracteres.");
            RuleFor(u => u.Senha).NotEmpty().WithMessage("A senha é obrigatória")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d])[A-Za-z\d\S]{8,}$")
                .WithMessage("A senha deve ter pelo menos 8 caracteres, incluindo letras maiúsculas, minúsculas, números e símbolos. EX:(Procon2025@)");

        }
    }
}
