namespace tuan_3.Repositories
{
    using tuan_3.Models;

    // Lớp giả lập dữ liệu sản phẩm (giữ lại để tham khảo, không còn được đăng ký DI)
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public MockProductRepository()
        {
            // Khởi tạo dữ liệu giả lập
            _products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "iPhone 15",
                    Price = 22990000,
                    Description = "Điện thoại Apple iPhone 15 128GB",
                    CategoryId = 1,
                    ImageUrl = "/images/default.png"
                },
                new Product
                {
                    Id = 2,
                    Name = "Samsung Galaxy S24",
                    Price = 19990000,
                    Description = "Điện thoại Samsung Galaxy S24 256GB",
                    CategoryId = 1,
                    ImageUrl = "/images/default.png"
                },
                new Product
                {
                    Id = 3,
                    Name = "MacBook Air M3",
                    Price = 27990000,
                    Description = "Laptop Apple MacBook Air M3 13 inch",
                    CategoryId = 2,
                    ImageUrl = "/images/default.png"
                },
                new Product
                {
                    Id = 4,
                    Name = "iPad Pro M4",
                    Price = 29990000,
                    Description = "Máy tính bảng Apple iPad Pro M4 11 inch",
                    CategoryId = 3,
                    ImageUrl = "/images/default.png"
                },
                new Product
                {
                    Id = 5,
                    Name = "AirPods Pro 2",
                    Price = 5990000,
                    Description = "Tai nghe không dây Apple AirPods Pro 2",
                    CategoryId = 4,
                    ImageUrl = "/images/default.png"
                }
            };
        }

        public Task<IEnumerable<Product>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Product>>(_products);
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            return Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
        }

        public Task AddAsync(Product product)
        {
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.CategoryId = product.CategoryId;
                existing.ImageUrl = product.ImageUrl;
                existing.ProductImages = product.ProductImages;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return Task.CompletedTask;
        }
    }
}
