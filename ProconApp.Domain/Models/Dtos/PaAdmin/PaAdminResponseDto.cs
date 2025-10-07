using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.PaAdmin
{
    public class PaAdminResponseDto
    {
        public Guid? IdPa { get; set; }
        public string? PaNumero { get; set; }
        public string? Ano { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdLocais { get; set; }
        public Guid? IdReclamacao { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? Status { get; set; }
        public string? Usuario { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public string? NomeLocais { get; set; }
        public string? UsuarioNome { get; set; }
    }
}
