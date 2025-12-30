using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class PessoaFisica : Pessoa
    {

        public string? Profissao { get; set; }
        public string? Rg { get; set; }
        public string? Expeditor { get; set; }
        public string? Cpf { get; set; }
        //public string? Telefone { get; set; }


        #region Relacionamento
        //public Pessoa? Pessoa{ get; set; }
        public ICollection<GrupoReclamantes>? GrupoReclamantes { get; set; }
        public ICollection<GrupoReclamantesAtendimento>? GrupoReclamantesAtendimento { get; set; }
        public ICollection<GrupoReclamantesDenuncia>? GrupoReclamantesDenuncia { get; set; }
        public ICollection<GrupoRepresentanteAtendimentoFisico>? GrupoRepresentanteAtendimentoFisico { get; set; }

        

        #endregion

    }
}
