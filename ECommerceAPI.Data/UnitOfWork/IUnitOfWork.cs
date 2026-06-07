using ECommerceAPI.Data.Repositories.Interfaces;

namespace ECommerceAPI.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        Task<int> SaveChangesAsync();
    }
}
