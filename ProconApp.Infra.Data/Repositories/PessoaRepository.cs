using Microsoft.EntityFrameworkCore;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Dtos.Atendimento;
using ProconApp.Domain.Models.Dtos.Endereco;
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
    //public  class PessoaRepository : BaseRepositoryanti<Pessoa>, IPessoaRepository
    public class PessoaRepository : BaseRepository<Pessoa, Guid>, IPessoaRepository
    {
        //public PessoaJuridica? CnpjInUse(string cnpj)
        //{
        //    using (var dataContext = new DataContext())
        //    {
        //        //var query = @"SELECT NomeSexo FROM SExo
        //        //            WHERE NOMESEXO = @NomeSexo";
        //        //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
        //        //{ NomeSexo = nomeSexo }).FirstOrDefault();
        //        return dataContext.Set<PessoaJuridica>().FirstOrDefault(s => s.Cnpj == cnpj);
        //    }
        //}

        //public PessoaFisica? CpfInUse(string cpf)
        //{
        //    using (var dataContext = new DataContext())
        //    {
        //        //var query = @"SELECT NomeSexo FROM SExo
        //        //            WHERE NOMESEXO = @NomeSexo";
        //        //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
        //        //{ NomeSexo = nomeSexo }).FirstOrDefault();
        //        return dataContext.Set<PessoaFisica>().FirstOrDefault(s => s.Cpf == cpf);
        //    }
        //}
        public PessoaRepository(SqlServerContext context) : base(context) { }
        public async Task<bool> CnpjInUseAsync(string cnpj)
        {
            //using (var dataContext = new DataContext())
            //{
            //    //var query = @"SELECT NomeSexo FROM SExo
            //    //            WHERE NOMESEXO = @NomeSexo";
            //    //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
            //    //{ NomeSexo = nomeSexo }).FirstOrDefault();
            //}
            return await _context.Set<PessoaJuridica>().AnyAsync(s => s.Cnpj == cnpj);
        }
        public async Task<bool> CpfInUseAsync(string cpf)
        {
            //using (var dataContext = new DataContext())
            //{
            //var query = @"SELECT NomeSexo FROM SExo
            //            WHERE NOMESEXO = @NomeSexo";
            //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
            //{ NomeSexo = nomeSexo }).FirstOrDefault();
            //    return dataContext.Set<PessoaFisica>().FirstOrDefault(s => s.Cpf == cpf);
            //}
            return await _context.Set<PessoaFisica>().AnyAsync(s => s.Cpf == cpf);
        }
        public async Task<PessoaFisica?> ConsultarPorCpfEmailNome(string? cpf, string? email, string? nome)
        {
            var query = _context.PessoasFisicas
         .Include(p => p.Sexo) // Inclui a entidade Sexo
         .Include(p => p.Endereco) // Inclui a entidade Endereco
         .AsQueryable();

            if (!string.IsNullOrEmpty(cpf))
            {
                query = query.Where(p => p.Cpf == cpf);
            }

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(p => p.Email == email);
            }

            if (!string.IsNullOrEmpty(nome))
            {
                query = query.Where(p => p.Nome.Contains(nome));
            }

            return await query.FirstOrDefaultAsync();
        }
        //public async Task<PessoaFisica?> ConsultarPorCpfEmailNome(string? cpf, string? email, string? nome)
        //{
        //    var query = _context.PessoasFisicas
        // .Include(p => p.Sexo) // Inclui a entidade Sexo
        // .Include(p => p.Endereco) // Inclui a entidade Endereco
        // .AsQueryable();

        //    if (!string.IsNullOrEmpty(cpf))
        //    {
        //        query = query.Where(p => p.Cpf == cpf);
        //    }

        //    if (!string.IsNullOrEmpty(email))
        //    {
        //        query = query.Where(p => p.Email == email);
        //    }

        //    if (!string.IsNullOrEmpty(nome))
        //    {
        //        query = query.Where(p => p.Nome.Contains(nome));
        //    }

        //    return await query.FirstOrDefaultAsync();
        //}
        public async Task<Pessoa>? GetById(Guid idPessoa)
        {
            return _context.Set<Pessoa>().Find(idPessoa);
        }
        public async Task<List<PessoaFisica>> GetPessoasFisicasComRelacionamentosAsync(string? nome)
        {
            var query = _context.Pessoas
                .OfType<PessoaFisica>()
                .Include(p => p.Endereco)
                .Include(p => p.Sexo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                query = query.Where(p => p.Nome.Contains(nome));
            }

            return await query.ToListAsync();
        }
        public async Task<PessoaFisica>? GetPessoasFisicasComIdRelacionamentosAsync(Guid idPessoa)
        {
            return await _context.Pessoas
                .OfType<PessoaFisica>()
                .Include(p => p.Endereco)
                .Include(p => p.Sexo)
                .FirstOrDefaultAsync(p => p.IdPessoa == idPessoa);
        }
        public async Task<PessoaJuridica>? GetPessoasJuridicaComIdRelacionamentosAsync(Guid idPessoa)
        {
            return await _context.Pessoas
                .OfType<PessoaJuridica>()
                .Include(p => p.Endereco)
                .FirstOrDefaultAsync(p => p.IdPessoa == idPessoa);
        }
        public async Task<List<PessoaFisica>> GetPessoasFisicasTodasComRelacionamentosAsync()
        {
            var query = _context.Pessoas
                .OfType<PessoaFisica>()
                .Include(p => p.Endereco)
                .Include(p => p.Sexo)
                .AsQueryable();



            return await query.ToListAsync();
        }
        public async Task<List<PessoaJuridica>> GetPessoasJuridicaComRelacionamentosAsync(string? nome)
        {
            var query = _context.Pessoas
                .OfType<PessoaJuridica>()
                .Include(p => p.Endereco)
                // .Include(p => p.Sexo) // se quiser trazer o Sexo também
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(nome))
            {
                query = query.Where(p => p.Nome.Contains(nome));
            }
            return await query.ToListAsync();
        }
        public async Task<List<PessoaJuridica>> GetPessoasTodasJuridicaComRelacionamentosAsync()
        {
            var query = _context.Pessoas
                .OfType<PessoaJuridica>()
                .Include(p => p.Endereco)
                // .Include(p => p.Sexo) // se quiser trazer o Sexo também
                .AsQueryable();

            return await query.ToListAsync();
        }
        public Task<Pessoa>? GetByCpfAsync(string cpf)
        {
            throw new NotImplementedException();
        }
        public async Task<PessoaJuridica> ConsultarPorCnpjEmailNome(string? cnpj, string? email, string? nome)
        {
            var query = _context.PessoasJuridicas
         .Include(p => p.Endereco) // Inclui a entidade Endereco
         .AsQueryable();

            if (!string.IsNullOrEmpty(cnpj))
            {
                query = query.Where(p => p.Cnpj == cnpj);
            }

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(p => p.Email == email);
            }

            if (!string.IsNullOrEmpty(nome))
            {
                query = query.Where(p => p.Nome.Contains(nome));
            }

            return await query.FirstOrDefaultAsync();
        }
        public async Task<bool> EmailInUseAsync(string email)
        {
            //using (var dataContext = new DataContext())
            //{
            //var query = @"SELECT NomeSexo FROM SExo
            //            WHERE NOMESEXO = @NomeSexo";
            //return dataContext.Database.GetDbConnection().Query<Sexo>(query, new
            //{ NomeSexo = nomeSexo }).FirstOrDefault();
            //    return dataContext.Set<PessoaFisica>().FirstOrDefault(s => s.Cpf == cpf);
            //}
            return await _context.Set<Pessoa>().AnyAsync(s => s.Email == email);
        }
        public async Task<bool> RgInUseAsync(string rg)
        {
            return await _context.Set<PessoaFisica>().AnyAsync(s => s.Rg == rg);
        }
        public async Task<Pessoa> GetByCpf(Guid cpf)
        {
            return _context.Set<Pessoa>().Find(cpf);
        }
        public async Task<Pessoa> GetByCnpj(Guid cnpj)
        {
            return _context.Set<Pessoa>().Find(cnpj);
        }
        //   public async Task<PagedResult<PessoaFisicaResponseDto>> GetPessoaFisicaCompletaComPaginacaoAsync(
        //int pageNumber,
        //int pageSize,
        //string? searchValue = null,
        //string? sortColumn = null,
        //string? sortDirection = null)
        //   {
        //       if (pageNumber <= 0) pageNumber = 1;
        //       if (pageSize <= 0) pageSize = 10;

        //       var queryBase = _context.Pessoas
        //           .OfType<PessoaFisica>()
        //           .AsQueryable();

        //       // pesquisa
        //       if (!string.IsNullOrEmpty(searchValue))
        //       {
        //           searchValue = searchValue.ToLower();
        //           queryBase = queryBase.Where(p =>
        //               (p.Nome ?? "").ToLower().Contains(searchValue) ||
        //               (p.Profissao ?? "").ToLower().Contains(searchValue) ||
        //               (p.Cpf ?? "").ToLower().Contains(searchValue) ||
        //               (p.Rg ?? "").ToLower().Contains(searchValue) ||
        //               (p.Telefone ?? "").ToLower().Contains(searchValue)
        //           );
        //       }

        //       // total de registros filtrados
        //       var totalCount = await queryBase.CountAsync();

        //       // ordenação
        //       if (!string.IsNullOrEmpty(sortColumn))
        //       {
        //           bool ascending = sortDirection?.ToLower() != "desc";
        //           queryBase = sortColumn switch
        //           {
        //               "nome" => ascending ? queryBase.OrderBy(p => p.Nome) : queryBase.OrderByDescending(p => p.Nome),
        //               "profissao" => ascending ? queryBase.OrderBy(p => p.Profissao) : queryBase.OrderByDescending(p => p.Profissao),
        //               "cpf" => ascending ? queryBase.OrderBy(p => p.Cpf) : queryBase.OrderByDescending(p => p.Cpf),
        //               "rg" => ascending ? queryBase.OrderBy(p => p.Rg) : queryBase.OrderByDescending(p => p.Rg),
        //               "telefone" => ascending ? queryBase.OrderBy(p => p.Telefone) : queryBase.OrderByDescending(p => p.Telefone),
        //               _ => queryBase.OrderBy(p => p.Nome)
        //           };
        //       }
        //       else
        //       {
        //           queryBase = queryBase.OrderBy(p => p.Nome);
        //       }

        //       // paginação e projeção para DTO
        //       var items = await queryBase
        //           .Skip((pageNumber - 1) * pageSize)
        //           .Take(pageSize)
        //           .Select(p => new PessoaFisicaResponseDto
        //           {
        //               IdPessoa = p.IdPessoa ?? Guid.Empty,
        //               Nome = p.Nome ?? string.Empty,
        //               Profissao = p.Profissao ?? string.Empty,
        //               Cpf = p.Cpf ?? string.Empty,
        //               Rg = p.Rg ?? string.Empty,
        //               Telefone = p.Telefone ?? string.Empty,
        //           })
        //           .ToListAsync();

        //       return new PagedResult<PessoaFisicaResponseDto>
        //       {
        //           Items = items,
        //           TotalCount = totalCount,
        //           PageNumber = pageNumber,
        //           PageSize = pageSize
        //       };
        //   }
        public async Task<PagedResult<PessoaFisicaResponseDto>> GetPessoaFisicaCompletaComPaginacaoAsync(
      int pageNumber, int pageSize, string? searchTerm = null)
        {
            // --- 1️⃣ Base da consulta: somente leitura, sem tracking ---
            var query = _context.PessoasFisicas
                .AsNoTracking()
                .Select(p => new
                {
                    p.IdPessoa,
                    p.Nome,
                    p.Profissao,
                    p.Cpf,
                    p.Rg,
                    p.Telefone
                });

            // --- 2️⃣ Aplicar filtro (apenas quando necessário) ---
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();

                query = query.Where(p =>
                    p.Nome.ToLower().Contains(term) ||
                    (p.Profissao ?? "").ToLower().Contains(term) ||
                    (p.Cpf ?? "").Contains(term) ||
                    (p.Rg ?? "").Contains(term) ||
                    (p.Telefone ?? "").Contains(term)
                );
            }

            // --- 3️⃣ Contagem total (executa COUNT apenas) ---
            var totalCount = await query.CountAsync();

            // --- 4️⃣ Paginação + projeção final ---
            var items = await query
                .OrderBy(p => p.Nome)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PessoaFisicaResponseDto
                {
                    IdPessoa = p.IdPessoa.Value,
                    Nome = p.Nome,
                    Profissao = p.Profissao,
                    Cpf = p.Cpf,
                    Rg = p.Rg,
                    Telefone = p.Telefone
                })
                .ToListAsync();

            // --- 5️⃣ Retornar o resultado ---
            return new PagedResult<PessoaFisicaResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


        //  public async Task<PagedResult<PessoaJuridicaResponseDto>> GetPessoaJuridicaCompletaComPaginacaoAsync(
        //int pageNumber,
        //int pageSize,
        //string? searchValue = null,
        //string? sortColumn = null,
        //string? sortDirection = null)
        //  {
        //      if (pageNumber <= 0) pageNumber = 1;
        //      if (pageSize <= 0) pageSize = 10;

        //      // Consulta base
        //      var queryBase = _context.Pessoas
        //          .OfType<PessoaJuridica>()
        //          .AsQueryable();

        //      // Filtro de pesquisa
        //      if (!string.IsNullOrEmpty(searchValue))
        //      {
        //          searchValue = searchValue.ToLower();
        //          queryBase = queryBase.Where(p =>
        //              (p.Nome ?? "").ToLower().Contains(searchValue) ||
        //              (p.Cnpj ?? "").Contains(searchValue) ||
        //              (p.InscricaoEstadual ?? "").Contains(searchValue) ||
        //              (p.InscricaoMunicipal ?? "").Contains(searchValue) ||
        //              (p.Telefone ?? "").Contains(searchValue)
        //          );
        //      }

        //      // Ordenação
        //      if (!string.IsNullOrEmpty(sortColumn))
        //      {
        //          sortDirection = sortDirection?.ToLower() == "desc" ? "desc" : "asc";

        //          queryBase = sortColumn switch
        //          {
        //              "Nome" => sortDirection == "asc" ? queryBase.OrderBy(p => p.Nome) : queryBase.OrderByDescending(p => p.Nome),
        //              "Cnpj" => sortDirection == "asc" ? queryBase.OrderBy(p => p.Cnpj) : queryBase.OrderByDescending(p => p.Cnpj),
        //              "InscricaoEstadual" => sortDirection == "asc" ? queryBase.OrderBy(p => p.InscricaoEstadual) : queryBase.OrderByDescending(p => p.InscricaoEstadual),
        //              "InscricaoMunicipal" => sortDirection == "asc" ? queryBase.OrderBy(p => p.InscricaoMunicipal) : queryBase.OrderByDescending(p => p.InscricaoMunicipal),
        //              _ => queryBase.OrderBy(p => p.Nome)
        //          };
        //      }
        //      else
        //      {
        //          queryBase = queryBase.OrderBy(p => p.Nome);
        //      }

        //      // Total antes da paginação
        //      var totalCount = await queryBase.CountAsync();

        //      // Paginação e projeção
        //      var items = await queryBase
        //          .Skip((pageNumber - 1) * pageSize)
        //          .Take(pageSize)
        //          .Select(p => new PessoaJuridicaResponseDto
        //          {
        //              IdPessoa = p.IdPessoa ?? Guid.Empty,
        //              Nome = p.Nome ?? string.Empty,
        //              Cnpj = p.Cnpj ?? string.Empty,
        //              InscricaoEstadual = p.InscricaoEstadual ?? string.Empty,
        //              InscricaoMunicipal = p.InscricaoMunicipal ?? string.Empty,
        //              Telefone = p.Telefone ?? string.Empty
        //          })
        //          .ToListAsync();

        //      return new PagedResult<PessoaJuridicaResponseDto>
        //      {
        //          Items = items,
        //          TotalCount = totalCount,
        //          PageNumber = pageNumber,
        //          PageSize = pageSize
        //      };
        //  }



        public async Task<PagedResult<PessoaJuridicaResponseDto>> GetPessoaJuridicaCompletaComPaginacaoAsync(
         int pageNumber, int pageSize, string? searchTerm = null)
        {
            // --- 1️⃣ Base da consulta: somente leitura, sem tracking ---
            var query = _context.PessoasJuridicas
                .AsNoTracking()
                .Select(p => new
                {
                    p.IdPessoa,
                    p.Nome,
                    p.InscricaoEstadual,
                    p.InscricaoMunicipal,
                    p.Cnpj,
                    p.Telefone
                });

            // --- 2️⃣ Aplicar filtro (apenas quando necessário) ---
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();

                query = query.Where(p =>
                    p.Nome.ToLower().Contains(term) ||
                    (p.InscricaoEstadual ?? "").ToLower().Contains(term) ||
                    (p.InscricaoMunicipal ?? "").ToLower().Contains(term) ||
                    (p.Cnpj ?? "").Contains(term) ||
                    (p.Telefone ?? "").Contains(term)
                );
            }

            // --- 3️⃣ Contagem total (executa COUNT apenas) ---
            var totalCount = await query.CountAsync();

            // --- 4️⃣ Paginação + projeção final ---
            var items = await query
                .OrderBy(p => p.Nome)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PessoaJuridicaResponseDto
                {
                    IdPessoa = p.IdPessoa.Value,
                    Nome = p.Nome,
                    InscricaoEstadual = p.InscricaoEstadual,
                    InscricaoMunicipal = p.InscricaoMunicipal,
                    Cnpj = p.Cnpj,
                    Telefone = p.Telefone
                })
                .ToListAsync();

            // --- 5️⃣ Retornar o resultado ---
            return new PagedResult<PessoaJuridicaResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


    }
}


