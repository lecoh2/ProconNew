using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ProconApp.Domain.Models.Dtos.Sexo
{
    public class SexoRequestDto
    {
        [MinLength(8, ErrorMessage = "Por favor, informeno mínimo {1} caracteres.")]
        [MaxLength(50, ErrorMessage = "Por favor, informeno máximo {1}caracteres.")]
        [Required(ErrorMessage = "Por favor, informe o nome da categoria.")]
        public string? NomeSexo { get; set; }
    }
}
