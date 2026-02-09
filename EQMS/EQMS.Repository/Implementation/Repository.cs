using EQMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EQMS.Repository.Implementation
{
    public class Repository<TEntity>
       : IRepository<TEntity>
       where TEntity : class
    {
        protected EQMSDbContext _dbContext;
        protected DbSet<TEntity> _dbSet;

        public Repository(EQMSDbContext context)
        {
            _dbContext = context;
            _dbSet = _dbContext.Set<TEntity>();
        }

        public virtual IQueryable<TEntity> Query(string sql)
        {
            return _dbSet.FromSqlRaw(sql);
        }

        public virtual void Add(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public virtual void AddRange(List<TEntity> entities)
        {
            _dbSet.AddRange(entities);
        }

        public virtual void Remove(TEntity entity)
        {
            var modeltype = entity.GetType();

            var log = new USER_LOG();
            log.LOG_ID = Guid.NewGuid().ToString();
            log.ACTIVITY_TABLE = entity.ToString();
            log.ENTERED_BY = modeltype.GetProperty("ENTERED_BY")?.GetValue(entity)?.ToString();
            log.ENTERED_TERMINAL = modeltype.GetProperty("ENTERED_TERMINAL")?.GetValue(entity)?.ToString();
            log.ENTERED_DATE = DateTime.Now;
            log.ACTIVITY_TYPE = "Delete";
            log.LOG_DATE = DateTime.Now;
            var updatedBy = modeltype.GetProperty("UPDATED_BY")?.GetValue(entity)?.ToString();
            if (!string.IsNullOrEmpty(updatedBy))
                log.USER_ID = Convert.ToInt32(updatedBy);

            _dbContext.USER_LOGs.Add(log);

            if (_dbContext.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
        }

        public virtual void RemoveRange(List<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                _dbSet.Remove(entity);
            }
        }

        public virtual void Remove(int id)
        {
            var entityToDelete = _dbSet.Find(id);
            Remove(entityToDelete);
        }

        public virtual void Remove(Expression<Func<TEntity, bool>> filter)
        {
            _dbSet.RemoveRange(_dbSet.Where(filter));
        }

        public virtual void Edit(TEntity entityToUpdate)
        {
            if (_dbContext.Entry(entityToUpdate).State == EntityState.Detached)
            {
                _dbSet.Attach(entityToUpdate);
            }
            _dbContext.Entry(entityToUpdate).State = EntityState.Modified;
        }

        public virtual int GetCount(Expression<Func<TEntity, bool>> filter = null)
        {
            IQueryable<TEntity> query = _dbSet;
            var count = 0;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            count = query.Count();
            return count;
        }

        public virtual IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> filter, string includeProperties = "")
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return query;
        }

        public virtual IQueryable<TEntity> Get()
        {
            return _dbSet;
        }

        public virtual IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> filter)
        {
            return _dbSet.Where(filter).AsQueryable();
        }

        public virtual async Task<TEntity?> GetById(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual (IList<TEntity> data, int total, int totalDisplay) Get(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = "", int pageIndex = 1, int pageSize = 10, bool isTrackingOff = false)
        {
            IQueryable<TEntity> query = _dbSet;
            var total = query.Count();
            var totalDisplay = total;

            if (filter != null)
            {
                query = query.Where(filter);
                totalDisplay = query.Count();
            }

            foreach (var includeProperty in includeProperties.Split
                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                var result = orderBy(query).Skip((pageIndex - 1) * pageSize).Take(pageSize);
                if (isTrackingOff)
                    return (result.AsNoTracking().ToList(), total, totalDisplay);
                else
                    return (result.ToList(), total, totalDisplay);
            }
            else
            {
                var result = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
                if (isTrackingOff)
                    return (result.AsNoTracking().ToList(), total, totalDisplay);
                else
                    return (result.ToList(), total, totalDisplay);
            }
        }

        //public virtual (IList<TEntity> data, int total, int totalDisplay) GetDynamic(
        //    Expression<Func<TEntity, bool>> filter = null,
        //    string orderBy = null,
        //    string includeProperties = "", int pageIndex = 1, int pageSize = 10, bool isTrackingOff = false)
        //{
        //    IQueryable<TEntity> query = _dbSet;
        //    var total = query.Count();
        //    var totalDisplay = query.Count();

        //    if (filter != null)
        //    {
        //        query = query.Where(filter);
        //        totalDisplay = query.Count();
        //    }

        //    foreach (var includeProperty in includeProperties.Split
        //        (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        //    {
        //        query = query.Include(includeProperty);
        //    }

        //    if (orderBy != null)
        //    {
        //        var result = query.OrderBy(orderBy).Skip((pageIndex - 1) * pageSize).Take(pageSize);
        //        if (isTrackingOff)
        //            return (result.AsNoTracking().ToList(), total, totalDisplay);
        //        else
        //            return (result.ToList(), total, totalDisplay);
        //    }
        //    else
        //    {
        //        var result = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        //        if (isTrackingOff)
        //            return (result.AsNoTracking().ToList(), total, totalDisplay);
        //        else
        //            return (result.ToList(), total, totalDisplay);
        //    }
        //}

        public virtual async Task<IList<TEntity>> Get(Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = "", bool isTrackingOff = false)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                var result = orderBy(query);

                if (isTrackingOff)
                    return await result.AsNoTracking().ToListAsync();
                else
                    return await result.ToListAsync();
            }
            else
            {
                if (isTrackingOff)
                    return await query.AsNoTracking().ToListAsync();
                else
                    return await query.ToListAsync();
            }
        }

        //Task<IQueryable<TEntity>> Get(Expression<Func<TEntity, bool>> filter, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy, string includeProperties, bool isTrackingOff)
        //{
        //    throw new NotImplementedException();
        //}

        //public virtual IList<TEntity> GetDynamic(Expression<Func<TEntity, bool>> filter = null,
        //    string orderBy = null,
        //    string includeProperties = "", bool isTrackingOff = false)
        //{
        //    IQueryable<TEntity> query = _dbSet;

        //    if (filter != null)
        //    {
        //        query = query.Where(filter);
        //    }

        //    foreach (var includeProperty in includeProperties.Split
        //        (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        //    {
        //        query = query.Include(includeProperty);
        //    }

        //    if (orderBy != null)
        //    {
        //        var result = query.OrderBy(orderBy);

        //        if (isTrackingOff)
        //            return result.AsNoTracking().ToList();
        //        else
        //            return result.ToList();
        //    }
        //    else
        //    {
        //        if (isTrackingOff)
        //            return query.AsNoTracking().ToList();
        //        else
        //            return query.ToList();
        //    }
        //}

        public virtual void UpdateRange(List<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                //var model = entity.GetType();
                //System.Reflection.PropertyInfo ct = model.GetProperty(nameof(BaseModel.CreatedTime));
                //ct.SetValue(entity, DateTime.Now);

                //var id = model.GetProperty(nameof(BaseModel.Id)).GetValue(entity, null);
                //var oldEntity = _dbSet.Find(id);
                //_context.Entry(oldEntity).State = EntityState.Detached;
                //var oldTime = oldEntity.GetType().GetProperty(nameof(BaseModel.CreatedTime))
                //    .GetValue(oldEntity, null);

                //model.GetProperty(nameof(BaseModel.CreatedTime)).SetValue(entity, oldTime);
                //model.GetProperty(nameof(BaseModel.UpdatedTime)).SetValue(entity, DateTime.Now);

                try
                {
                    _dbSet.Attach(entity);
                }
                catch
                {
                    _dbContext.Entry(entity).State = EntityState.Detached;
                    _dbSet.Attach(entity);
                }
                _dbContext.Entry(entity).State = EntityState.Modified;
            }
        }
    }
}