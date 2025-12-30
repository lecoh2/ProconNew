using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Fotos
{
    public class FotosRequestDto
    {
        public Guid IdUsuario { get; set; }
        public string Foto { get; set; } = string.Empty;
    }
}
