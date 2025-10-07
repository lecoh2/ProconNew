using ProconApp.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Domain.Models.Entities
{
    public class Triagem
    {
        public Guid? IdTriagem { get; set; }
        public DateTime? DataChegada { get; set; }
        public DateTime? DataSaida { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string? Orientacao { get; set; }
        public Guid? IdControleTriagem { get; set; }
        public Guid? IdPessoa { get; set; }
        public Guid? IdEmpresa { get; set; }
        public Guid? IdUsuario { get; set; }
        public Guid? IdTipoTriagem { get; set; }

        #region Relacionamentos
        public PessoaFisica? Reclamante { get; set; } // <- aqui é PessoaFisica
        public PessoaJuridica? Empresa { get; set; }
        public ControleTriagem? ControleTriagem { get; set; }
        public Usuario? Usuario { get; set; }
        public TipoTriagem? TipoTriagem { get; set; }
        public ICollection<TriagemHistorico> Historicos { get; set; } = new List<TriagemHistorico>();
        #endregion
    }
}

