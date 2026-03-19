namespace tuan_3.Repositories
{
    using tuan_3.Models;

    // Interface định nghĩa các thao tác CRUD cho Category (async)
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
    }
}
