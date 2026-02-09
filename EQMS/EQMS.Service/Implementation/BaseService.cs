using EQMS.Repository;
using EQMS.Repository.Interface;
using EQMS.Repository.UnitOfWork;
using EQMS.Service.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EQMS.Service.Implementation
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : class
    {
        private readonly ICommonServices _commonService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<TEntity> _repository;
        public BaseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repository = unitOfWork.Repository<TEntity>();
        }
        public BaseService(IUnitOfWork unitOfWork, ICommonServices commonService)
        {
            _unitOfWork = unitOfWork;
            _repository = unitOfWork.Repository<TEntity>();
            _commonService = commonService;
        }

        public virtual async Task DeleteAsync(int id)
        {
            _repository.Remove(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(TEntity entity)
        {
            _repository.Remove(entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public virtual async Task<TEntity> FindAsync(int id)
        {
            return await _repository.GetById(id);
        }


        public async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> filter)
        {
            return await _repository.Get(filter).ToListAsync();
        }

        public virtual async Task<IEnumerable<TEntity>> GetAsync()
        {
            return await _repository.Get().ToListAsync();
        }
        public virtual IQueryable<TEntity> Get()
        {
            return _repository.Get();
        }
        //public virtual Task<Pagination<TEntity>> GetAsync(int pageNumber, int pageSize)
        //{
        //    return _repository.GetAsync(pageNumber, pageSize);
        //}

        public virtual async Task InsertAsync(TEntity entity, bool save = true)
        {
            _repository.Add(entity);
            if (save)
            {
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public virtual async Task InsertRange(List<TEntity> entities, bool save = true)
        {
            _repository.AddRange(entities);
            if (save)
            {
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public virtual async Task UpdateAsync(TEntity entity, bool save = true)
        {
            _repository.Edit(entity);
            if (save)
            {
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public virtual async Task UpdateRange(List<TEntity> entities, bool save = true)
        {
            _repository.UpdateRange(entities);
            if (save)
            {
                await _unitOfWork.SaveChangesAsync();
            }
        }

        //public virtual async Task AddOrUpdate(TEntity entity)
        //{
        //    _repository.AddOrUpdate(entity);
        //    await _unitOfWork.SaveChangesAsync();
        //}

        public virtual int GetLastId(string table, string columnName)
        {
            return _commonService.GetLastId(table, columnName);
        }
    }
}