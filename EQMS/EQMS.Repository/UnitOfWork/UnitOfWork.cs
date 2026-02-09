using EQMS.Domain.Entities;
using EQMS.Repository.Implementation;
using System.Collections;

namespace EQMS.Repository.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly EQMSDbContext _dbContext;
        private bool _disposed;
        private readonly Hashtable _repositories;
        //private ICategoryInfoRepository _categoryInfoRepository;
        public UnitOfWork(EQMSDbContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new Hashtable();
        }

        public virtual Task<int> SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                _repositories.Add(type, new Repository<TEntity>(_dbContext));
            }
            return (IRepository<TEntity>)_repositories[type];
        }

        //public ICategoryInfoRepository ICategoryInfoRepository
        //{
        //    get
        //    {
        //        if (_categoryInfoRepository == null)
        //        {
        //            this._categoryInfoRepository = new CategoryInfoRepository(_dbContext);
        //        }
        //        return _categoryInfoRepository;
        //    }
        //}

        public void Dispose()
        {
            //Dispose(true);
            //GC.SuppressFinalize(this);
        }

        public virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _dbContext.Dispose();
                }
            }
            _disposed = true;
        }
    }
}