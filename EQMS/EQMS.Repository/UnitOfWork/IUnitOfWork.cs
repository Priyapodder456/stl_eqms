
namespace EQMS.Repository.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveChangesAsync();

        IRepository<TEntity> Repository<TEntity>() where TEntity : class;

        //ICategoryInfoRepository ICategoryInfoRepository { get; }
    }
}