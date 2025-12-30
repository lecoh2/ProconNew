using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class NotificacaoIntimacao
    {
        public Guid? IdNotificacao { get; set; }      
        public Guid? IdReclamacao { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdControleNotificacao { get; set; }
        public TipoNotificacao? TipoNotificacao { get; set; }
        public string? Texto { get; set; }
        public string? NumeroProcesso { get; set; }
        public string? AnoProcesso { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        #region 
      
       
        public Reclamacao? Reclamacao { get; set; }
        public Usuario? Usuario { get; set; }
        public ControleNotificacao? ControleNotificacao { get; set; }



        #endregion
    }
}
