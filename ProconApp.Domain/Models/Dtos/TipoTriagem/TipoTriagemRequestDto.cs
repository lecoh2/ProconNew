using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.TipoTriagem
{
    public class TipoTriagemRequestDto
    {
        [MinLength(4, ErrorMessage = "Por favor, informe no mínimo {1} caracteres.")]
        [Required(ErrorMessage = "Por favor, nome do tipo de triagem não pode ficar em branco.")]
        public string? NomeTipoTriagem { get; set; }
    }
}
