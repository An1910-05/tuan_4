namespace tuan_3.Repositories
{
    using tuan_3.Models;

    // Interface định nghĩa các thao tác CRUD cho Product (async)
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
