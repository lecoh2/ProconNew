using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Reclamacao;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    public class ControleReclamacaoRepository : BaseRepository<ControleReclamacao, Guid>, IControleReclamacaoRepository
    {
        public ControleReclamacaoRepository(SqlServerContext context)
: base(context)
        {
        }
        public async Task<int> GetAnoAtualAsync(int anoAtual)
        {
            return await _context.ControleReclamacao
                .CountAsync(cv => cv.AnoBase == anoAtual.ToString());
        }
        public async Task<int> GetUltimoCodigolAsync(int anoAtual)
        {
            return await _context.ControleReclamacao
                .Where(cv => cv.AnoBase == anoAtual.ToString())
                .OrderByDescending(cv => cv.DataCadastro)
                .Select(cv => (int)cv.Codigo)
                .FirstOrDefaultAsync();
        }

        public async Task<ReclamacaoResponseDto> ObterRelatorioReclamacao(int codigo, string anoBase)
        {
            var resultado = await _context.Reclamacao
                    .Where(r => r.ControleReclamacao.Codigo == codigo
             && r.ControleReclamacao.AnoBase == anoBase)
    .Select(r => new ReclamacaoResponseDto
    {
        Codigo = r.ControleReclamacao.Codigo,
        AnoBase = r.ControleReclamacao.AnoBase,
        Descricao = r.Descricao,
        DataAudiencia = r.DataAudiencia,
        Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,
        //Reclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Nome).ToList(),
        //CpfReclamantes = r.GrupoReclamantes.Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
        //Reclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Nome).ToList(),
        //CnpjReclamadas = r.GrupoReclamadas.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),
        Usuario = r.Usuario.Pessoa.Nome
    })
    .FirstOrDefaultAsync();

            return resultado;
        }


    }
}

