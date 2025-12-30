using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Usuario
{
    public class AutenticarUsuarioRequestDto
    {
        [MinLength(4, ErrorMessage = "Por favor, informe no mínimo {1} caracteres.")]
        [Required(ErrorMessage = "Por favor, informe o login seu login.")]
        public string? Login { get; set; }
      
        [Required(ErrorMessage = "Por favor, informe a sua senha.")]
        public string? Senha { get; set; }
        // 🔹 Preenchido automaticamente pelo controller

    }
}
