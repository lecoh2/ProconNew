using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class PessoaJuridica : Pessoa
    {
        public string? Cnpj { get; set; }      
        public string? InscricaoEstadual { get; set; }
        public string? InscricaoMunicipal { get; set; }

        #region relacionamento
        public ICollection<GrupoReclamadas>? GrupoReclamadas { get; set; }
        public ICollection<GrupoReclamadasAtendimento>? GrupoReclamadasAtendimento { get; set; }
        public ICollection<GrupoReclamantesAtendimentoPJ>? GrupoReclamantesAtendimentoPJ { get; set; }
        public ICollection<GrupoReclamadasDenuncia>? GrupoReclamadasDenuncia{ get; set; }
        public ICollection<GrupoRepresentanteAtendimentoJuridico>? GrupoRepresentanteAtendimentoJuridico { get; set; }
 
        #endregion
    }
}
