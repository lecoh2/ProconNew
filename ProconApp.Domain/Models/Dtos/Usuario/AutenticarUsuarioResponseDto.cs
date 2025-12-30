using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Models.Dtos.Nivel;

namespace ProconApp.Domain.Models.Dtos.Usuario
{
    public class AutenticarUsuarioResponseDto
    {
        public Guid? IdUsuario { get; set; }
        public string? Login { get; set; }     
        public List<NivelResponseDto>? Nivel{ get; set; }
        public DateTime? DataHoraAcesso { get; set; }
        public DateTime? DataHoraExpiracao { get; set; }
        public string? AccessToken { get; set; }
        public string? NomeUsuario { get; set; }
        public string? Sexo { get; set; }
        public string? Foto { get; set; }
        public string? IpAcesso { get; set; }
    }
}
