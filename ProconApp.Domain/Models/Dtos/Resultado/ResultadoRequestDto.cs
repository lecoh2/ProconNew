using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Resultado
{
    public class ResultadoRequestDto
    {
        [MinLength(4, ErrorMessage = "Por favor, informeno mínimo {1} caracteres.")]
        [MaxLength(50, ErrorMessage = "Por favor, informeno máximo {1}caracteres.")]
        [Required(ErrorMessage = "Por favor, informe o nome da categoria.")]
        public string? NomeResultado { get; set; }
    }
}
