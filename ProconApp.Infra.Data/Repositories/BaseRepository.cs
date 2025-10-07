using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public abstract class BaseRepository<TEntity, TID> : IDisposable
 where TEntity : class
    {
        protected readonly SqlServerContext _context;
        //atributo para armazenar o contexto
        private readonly DbSet<TEntity> _dbSet;
        //atributo para manipular as classes de entidade
        //construtor para a injeção de dependência
        protected BaseRepository(SqlServerContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }
        //método para gravar um registro no banco de dados
        public virtual async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }
        //método para atualizar um registro no banco de dados
        public virtual async Task UpdateAsync(TEntity entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync(); // agora faz sentido ser async
        }
        //  método para excluir um registro no banco de dados
        public virtual async Task RemoveAsync(TEntity entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(); // agora faz sentido ser async
        }
        //método para consultar 1 registro baseado no id
        public virtual async Task<TEntity?> GetByIdAsync(TID id)
        {
            return await _dbSet.FindAsync(id);
        }


        //método para consultar todos os registros
        public virtual async Task<List<TEntity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public List<TEntity> GetAllOrderedBy<TKey>(Expression<Func<TEntity, TKey>> orderBy)
        {
            return _context.Set<TEntity>().OrderBy(orderBy).ToList();
        }
        public virtual async Task<List<TEntity>> GetAllOrderedByAsync<TKey>(Expression<Func<TEntity, TKey>> orderBy)
        {
            return await _dbSet.OrderBy(orderBy).ToListAsync();
        }
        //método para consultar vários registros baseado em condição(ões)
        public virtual async Task<List<TEntity>> GetAllAsync
        (Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
        //método para consultar vários registros
        //baseado em condição(ões) com paginação
        public virtual async Task
        <(List<TEntity> Data, int TotalRecords)> GetAllAsync(
        Expression<Func<TEntity, bool>> predicate,
        int pageNumber,
        int pageSize
        )
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;
            var query = _dbSet.Where(predicate);
            var totalRecords = await query.CountAsync();
            //Paginação
            var data = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
            //Retornando o resultado
            return (data, totalRecords);
        }

        public void Dispose()
        {
           _context.Dispose();
        }
    }
}