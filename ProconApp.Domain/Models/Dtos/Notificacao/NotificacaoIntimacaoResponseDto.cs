using ProconApp.Domain.Models.Entities;
using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Dtos.Notificacao
{
    public class NotificacaoIntimacaoResponseDto
    {
        public Guid? IdNotificacao { get; set; }
        public Guid? IdControleNotificacao { get; set; }
        public Guid? IdControleReclamacao { get; set; }
        public Guid? IdUsuario { get; set; }

        public TipoNotificacao? TipoNotificacao { get; set; }
        public string? Texto { get; set; }
        public string? NumeroProcesso { get; set; }
       // public string? AnoProcesso { get; set; }
        public int? Codigo { get; set; }
        public string? AnoBase { get; set; }
        public Guid? IdReclamacao { get; set; }
        public DateTime? DataCadastro { get; set; }


        #region 

        //public List<string> Reclamantes { get; set; } = new();
        //public List<string> CpfReclamantes { get; set; } = new();
        //public List<string> Reclamadas { get; set; } = new();
        //public List<string> CnpjReclamadas { get; set; } = new();

        public string? Usuario { get; set; }
        #endregion
    }
}
