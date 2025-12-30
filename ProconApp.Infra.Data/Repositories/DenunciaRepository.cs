using Azure.Core;
using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Artigo;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Denuncia;
using ProconApp.Domain.Models.Dtos.paginacao;
using ProconApp.Domain.Models.Dtos.Pessoa;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    public class DenunciaRepository : BaseRepository<Denuncia, Guid>, IDenunciaRepository
    {
        public DenunciaRepository(SqlServerContext context) : base(context)
        {
        }
        public async Task<DenunciaResponseDto> GetDenunciaComGrupoReclamantesAsync(Guid idDenuncia)
        {
            var result = await _context.Denuncia
            .Where(r => r.IdDenuncia == idDenuncia)
            .Select(r => new DenunciaResponseDto
            {
                Codigo = r.ControleDenuncia.Codigo.ToString(),
                AnoBase = r.ControleDenuncia.AnoBase,
                IdDenuncia = r.IdDenuncia,
                Denuncia_Fato = r.Denuncia_Fato,
                DataCadastro = r.DataCadastro,
                //Hora = r.Hora.HasValue ? r.Hora.Value.ToString(@"hh\:mm") : null,

                // Nomes dos Reclamantes
                GrupoReclamantesDenuncia = r.GrupoReclamantesDenuncia
                    .Select(gr => gr.PessoaFisica.Nome)
                    .ToList(),

                // CPFs dos Reclamantes
                GrupoReclamantesDenunciaCpf = r.GrupoReclamantesDenuncia
                    .Select(gr => gr.PessoaFisica.Cpf ?? "")
                    .ToList(),

                // Nomes das Reclamadas
                GrupoReclamadasDenuncia = r.GrupoReclamadasDenuncia
                    .Select(gr => gr.PessoaJuridica.Nome)
                    .ToList(),

                // CNPJs das Reclamadas
                GrupoReclamadasDenunciaCnpj = r.GrupoReclamadasDenuncia
                    .Select(gr => gr.PessoaJuridica.Cnpj ?? "")
                    .ToList(),

                // Nome do Usuário

            })
            .FirstOrDefaultAsync();

            return result;
        }
        public async Task<List<DenunciaResponseDto>> GetDenunciaCompletaAsync()
        {
            var resultado = await _context.Denuncia
                .OrderBy(r => Convert.ToInt32(r.ControleDenuncia.Codigo))
                .ThenBy(r => r.ControleDenuncia.AnoBase)
                .Select(r => new DenunciaResponseDto
                {
                    Codigo = r.ControleDenuncia.Codigo.ToString(),
                    AnoBase = r.ControleDenuncia.AnoBase,
                    IdDenuncia = r.IdDenuncia,
                    Denuncia_Fato = r.Denuncia_Fato,
                    DataCadastro = r.DataCadastro,

                    GrupoReclamantesDenuncia = r.GrupoReclamantesDenuncia
                                   .Select(gr => gr.PessoaFisica.Nome).ToList(),
                    GrupoReclamantesDenunciaCpf = r.GrupoReclamantesDenuncia
                                      .Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
                    GrupoReclamadasDenuncia = r.GrupoReclamadasDenuncia
                                  .Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasDenunciaCnpj = r.GrupoReclamadasDenuncia
                                       .Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),


                    Usuario = r.Usuario.Pessoa.Nome
                })
                .ToListAsync();

            return resultado;
        }
        public async Task<Denuncia>? GetById(Guid idDenuncia)
        {
            return _context.Set<Denuncia>().Find(idDenuncia);
        }

        public async Task<List<DenunciaResponseDto>> GetDenunciaCompletaByIdAsync(Guid id)
        {
            var resultado = await _context.Denuncia
                .Where(a => a.IdDenuncia == id)
                .OrderBy(a => Convert.ToInt32(a.ControleDenuncia.Codigo))
                .ThenBy(a => a.ControleDenuncia.AnoBase)
                .Select(a => new DenunciaResponseDto
                {
                    Codigo = a.ControleDenuncia.Codigo.HasValue
                        ? a.ControleDenuncia.Codigo.Value.ToString()
                        : string.Empty,
                    AnoBase = a.ControleDenuncia.AnoBase,
                    IdDenuncia = a.IdDenuncia,
                    IdControleDenuncia = a.IdControleDenuncia,
                    Denuncia_Fato = a.Denuncia_Fato,
                    DataAtualizacao = a.DataAtualizacao,
                    DataCadastro = a.DataCadastro,
                    IdUsuario = a.IdUsuario,
                    Usuario = a.Usuario.Pessoa.Nome,

                    // Reclamantes PF
                    GrupoReclamantesDenunciaSimples = a.GrupoReclamantesDenuncia
                        .Select(gr => new PessoaSimplesDto
                        {
                            Id = gr.PessoaFisica.IdPessoa ?? Guid.Empty,
                            Nome = gr.PessoaFisica.Nome
                        }).ToList(),

                    GrupoReclamadasDenunciaSimples = a.GrupoReclamadasDenuncia
                        .Select(gr => new PessoaSimplesDto
                        {
                            Id = gr.PessoaJuridica.IdPessoa ?? Guid.Empty,
                            Nome = gr.PessoaJuridica.Nome
                        }).ToList(),

                    GrupoArtigosDenunciaSimples = a.GrupoArtigosDenuncia
                        .Select(gr => new ArtigoSimplesDto
                        {
                            IdArtigo = gr.Artigo.IdArtigo ?? Guid.Empty,
                            Titulo = gr.Artigo.Titulo
                        }).ToList()
                })
                .ToListAsync();

            return resultado;
        }
        public async Task<Denuncia> ObterRelatorioDenunciaUpdate(Guid idDenuncia)
        {
            return await _context.Denuncia
                .Include(r => r.ControleDenuncia)                
                .Include(r => r.GrupoReclamadasDenuncia)
                    .ThenInclude(gr => gr.PessoaJuridica)
                .Include(r => r.GrupoReclamantesDenuncia)
                    .ThenInclude(gr => gr.PessoaFisica)        
                .Include(r => r.GrupoArtigosDenuncia)
                    .ThenInclude(r => r.Artigo)
                .FirstOrDefaultAsync(r => r.IdDenuncia == idDenuncia);
        }
        public async Task<(int? Codigo, string? AnoBase)> ObterCodigoEAnoBaseAsync(Guid idDenuncia)
        {
            var result = await _context.Denuncia
                .Where(a => a.IdDenuncia == idDenuncia)
                .Select(a => new
                {
                    Codigo = (int?)a.ControleDenuncia.Codigo,
                    AnoBase = a.ControleDenuncia.AnoBase
                })
                .FirstOrDefaultAsync();

            return result != null ? (result.Codigo, result.AnoBase) : (null, null);
        }

        public async Task<Denuncia> GetByIdControleDenuncia(Guid idDenuncia)
        {
            return await _context.Set<Denuncia>()
       .FirstOrDefaultAsync(r => r.IdDenuncia == idDenuncia);
        }

        public async Task<List<Denuncia>> GetDenunciaComRelacionamentosAsync()
        {
            return await _context.Set<Denuncia>()

                .Include(t => t.ControleDenuncia)
                .OrderBy(t => t.ControleDenuncia.Codigo)
                .ThenBy(t => t.ControleDenuncia.AnoBase)
                .ToListAsync();
        }

        public async Task<Denuncia> ObterRelatorioDenuncia(int codigo, string anoBase)
        {
            return await _context.Set<Denuncia>()

        .Include(t => t.ControleDenuncia)

        .FirstOrDefaultAsync(t => t.ControleDenuncia.Codigo == codigo && t.ControleDenuncia.AnoBase == anoBase);
        }

        public async Task<DenunciaResponseDto> ObterRelatorioDenunciaPdf(int codigo, string anoBase)
        {
            return await _context.Denuncia
                .Include(r => r.Usuario)
                    .ThenInclude(u => u.Pessoa)
                .Include(r => r.GrupoReclamantesDenuncia)
                    .ThenInclude(gr => gr.PessoaFisica)
                .Include(r => r.GrupoReclamadasDenuncia)
                    .ThenInclude(gr => gr.PessoaJuridica)            
              
                .Include(r => r.ControleDenuncia)
                .Where(r => r.ControleDenuncia.Codigo == codigo && r.ControleDenuncia.AnoBase == anoBase)
                .Select(r => new DenunciaResponseDto
                {
                    Codigo = r.ControleDenuncia.Codigo.ToString(),
                    AnoBase = r.ControleDenuncia.AnoBase,
                    Denuncia_Fato = r.Denuncia_Fato,
                   
                    DataCadastro = r.DataCadastro,
                   
                    Usuario = r.Usuario.Pessoa.Nome,

                    // Listas de Reclamantes / Reclamadas
                    GrupoReclamantesDenuncia = r.GrupoReclamantesDenuncia
                        .Select(gr => gr.PessoaFisica.Nome)
                        .ToList(),

                    GrupoReclamadasDenuncia = r.GrupoReclamadasDenuncia
                        .Select(gr => gr.PessoaJuridica.Nome)
                        .ToList(),

                    // Representantes
                
                })
                .FirstOrDefaultAsync();
        }
        public async Task<Denuncia?> GetDenunciaComControleAsync(Guid idDenuncia)
        {
            return await _context.Denuncia
                .Include(t => t.ControleDenuncia)
                .FirstOrDefaultAsync(t => t.IdDenuncia == idDenuncia);
        }

        public Task<Denuncia> GetDenunciaComRelacionamentosIdAsync(Guid idTriagem)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedResult<DenunciaResponseDto>> GetDenunciaCompletoComPaginacaoAsync(
     int pageNumber, int pageSize, string? searchTerm = null)
        {
            // 1. Base da query
            var queryBase = _context.Denuncia.AsQueryable();

            // 2. Aplicar filtro se houver searchTerm
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();

                queryBase = queryBase.Where(r =>
                    r.GrupoReclamantesDenuncia.Any(gr => gr.PessoaFisica.Nome.ToLower().Contains(searchTerm)) ||
                    r.GrupoReclamadasDenuncia.Any(gr => gr.PessoaJuridica.Nome.ToLower().Contains(searchTerm)) ||
                    r.ControleDenuncia.Codigo.ToString().Contains(searchTerm) ||
                    r.ControleDenuncia.AnoBase.ToString().Contains(searchTerm)  ||
                    r.GrupoReclamantesDenuncia.Any(gr => gr.PessoaFisica.Cpf.ToLower().Contains(searchTerm)) ||
                    r.GrupoReclamadasDenuncia.Any(gr => gr.PessoaJuridica.Cnpj.ToLower().Contains(searchTerm))
                );
            }

            // 3. Ordenar depois do filtro
            var queryOrdenada = queryBase
                .OrderBy(r => r.ControleDenuncia.Codigo)
                .ThenBy(r => r.ControleDenuncia.AnoBase);

            // 4. Obter total de registros
            var totalCount = await queryOrdenada.CountAsync();

            // 5. Aplicar paginação
            var items = await queryOrdenada
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new DenunciaResponseDto
                {
                    IdDenuncia = r.IdDenuncia,
                    Codigo = r.ControleDenuncia.Codigo.HasValue ? r.ControleDenuncia.Codigo.Value.ToString() : null,
                    AnoBase = r.ControleDenuncia.AnoBase,
                    Denuncia_Fato = r.Denuncia_Fato,
                    DataCadastro = r.DataCadastro,
                    GrupoReclamantesDenuncia = r.GrupoReclamantesDenuncia.Select(gr => gr.PessoaFisica.Nome).ToList(),
                    GrupoReclamantesDenunciaCpf = r.GrupoReclamantesDenuncia.Select(gr => gr.PessoaFisica.Cpf ?? "").ToList(),
                    GrupoReclamadasDenuncia = r.GrupoReclamadasDenuncia.Select(gr => gr.PessoaJuridica.Nome).ToList(),
                    GrupoReclamadasDenunciaCnpj = r.GrupoReclamadasDenuncia.Select(gr => gr.PessoaJuridica.Cnpj ?? "").ToList(),
                    Usuario = r.Usuario.Pessoa.Nome
                })
                .ToListAsync();

            // 6. Retornar resultado paginado
            return new PagedResult<DenunciaResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


    }
}
