using EQMS.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EQMS.Service.Interface
{
    public interface IBaseService<TEntity>
    {
     
        Task<IEnumerable<TEntity>> GetAsync();
        IQueryable<TEntity> Get();
        //Task<Pagination<TEntity>> GetAsync(int pageNumber, int pageSize);
        Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> filter);
        Task<TEntity> FindAsync(int id);
        //Task<TEntity> FindAsync(Expression<Func<TEntity, bool>> filter);
        Task InsertAsync(TEntity entity, bool save = true);
        Task InsertRange(List<TEntity> entities, bool save = true);
        Task UpdateAsync(TEntity entity, bool save = true);
        Task UpdateRange(List<TEntity> entities, bool save = true);
        Task DeleteAsync(int id);
        Task DeleteAsync(TEntity entity);
        //Task AddOrUpdate(TEntity entity);
        int GetLastId(string table, string columnName);
    }
}
