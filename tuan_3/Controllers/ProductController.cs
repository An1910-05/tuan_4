using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using tuan_3.Models;
using tuan_3.Repositories;
using tuan_3.Utility;

namespace tuan_3.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment webHostEnvironment,
            ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        // GET: Product/Index - Hiển thị danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        // GET: Product/Display/5 - Hiển thị chi tiết sản phẩm
        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // GET: Product/Add - Hiển thị form thêm sản phẩm
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Add()
        {
            // Nạp danh sách danh mục vào SelectList để hiển thị dropdown
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // POST: Product/Add - Xử lý thêm sản phẩm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Add(Product product, IFormFile? imageFile, List<IFormFile>? imageFiles)
        {
            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh đại diện
                if (imageFile != null)
                {
                    product.ImageUrl = await SaveImage(imageFile);
                }

                // Xử lý upload nhiều ảnh phụ
                if (imageFiles != null && imageFiles.Count > 0)
                {
                    product.ProductImages = new List<ProductImage>();
                    foreach (var file in imageFiles)
                    {
                        product.ProductImages.Add(new ProductImage
                        {
                            Url = await SaveImage(file)
                        });
                    }
                }

                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }

            // Nếu validation thất bại, nạp lại danh sách danh mục
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(product);
        }

        // GET: Product/Update/5 - Hiển thị form cập nhật sản phẩm
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Update(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Product/Update - Xử lý cập nhật sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Update(int id, Product product, IFormFile? imageFile, List<IFormFile>? imageFiles)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Cập nhật thông tin cơ bản
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;

                // Nếu có upload ảnh mới thì cập nhật, không thì giữ ảnh cũ
                if (imageFile != null)
                {
                    existingProduct.ImageUrl = await SaveImage(imageFile);
                }

                // Xử lý upload nhiều ảnh phụ mới
                if (imageFiles != null && imageFiles.Count > 0)
                {
                    existingProduct.ProductImages = new List<ProductImage>();
                    foreach (var file in imageFiles)
                    {
                        existingProduct.ProductImages.Add(new ProductImage
                        {
                            Url = await SaveImage(file)
                        });
                    }
                }

                await _productRepository.UpdateAsync(existingProduct);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: Product/Delete/5 - Hiển thị trang xác nhận xóa
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: Product/DeleteConfirmed - Xử lý xóa sản phẩm
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                // Xóa file ảnh đại diện
                DeleteImageFile(product.ImageUrl);

                // Xóa file ảnh phụ
                if (product.ProductImages != null)
                {
                    foreach (var img in product.ProductImages)
                    {
                        DeleteImageFile(img.Url);
                    }
                }
            }

            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: Product/DeleteMainImage/5 - Xóa ảnh đại diện
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> DeleteMainImage(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            DeleteImageFile(product.ImageUrl);
            product.ImageUrl = null;
            await _productRepository.UpdateAsync(product);

            return RedirectToAction(nameof(Update), new { id });
        }

        // POST: Product/DeleteSubImage - Xóa 1 ảnh phụ
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> DeleteSubImage(int imageId, int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            var image = product.ProductImages?.FirstOrDefault(i => i.Id == imageId);
            if (image != null)
            {
                DeleteImageFile(image.Url);
                _context.ProductImages.Remove(image);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Update), new { id = productId });
        }

        // Hàm lưu ảnh vào wwwroot/images và trả về đường dẫn tương đối
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

            // Tạo thư mục nếu chưa tồn tại
            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            // Tạo tên file duy nhất để tránh trùng lặp
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(imagesFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/images/" + uniqueFileName;
        }

        // Hàm xóa file ảnh khỏi wwwroot
        private void DeleteImageFile(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
