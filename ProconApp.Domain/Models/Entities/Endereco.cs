using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Endereco
    {
        public Guid IdEndereco { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? Bairro { get; set; }
        public string? Cep { get; set; }
        public string? Localidade { get; set; }
        public string? Uf { get; set; }
        public Guid? IdPessoa { get; set; }
        //public Guid? ReclamanteId { get; set; }
        //public Guid? ReclamadaId { get; set; }
        //public Guid? ReclamantePjId { get; set; }
        //public int? Status { get; set; }

        #region Relacionamento
        public virtual Pessoa? Pessoa { get; set; }

        #endregion
    }
}
