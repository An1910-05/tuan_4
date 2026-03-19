using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using tuan_3.Models;
using tuan_3.Repositories;
using tuan_3.Utility;

namespace tuan_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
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

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        public async Task<IActionResult> Add()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Product product, IFormFile? imageFile, List<IFormFile>? imageFiles)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                    product.ImageUrl = await SaveImage(imageFile);

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    product.ProductImages = new List<ProductImage>();
                    foreach (var file in imageFiles)
                        product.ProductImages.Add(new ProductImage { Url = await SaveImage(file) });
                }

                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(product);
        }

        public async Task<IActionResult> Update(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Product product, IFormFile? imageFile, List<IFormFile>? imageFiles)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _productRepository.GetByIdAsync(id);
                if (existing == null) return NotFound();

                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.CategoryId = product.CategoryId;

                if (imageFile != null)
                    existing.ImageUrl = await SaveImage(imageFile);

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    existing.ProductImages = new List<ProductImage>();
                    foreach (var file in imageFiles)
                        existing.ProductImages.Add(new ProductImage { Url = await SaveImage(file) });
                }

                await _productRepository.UpdateAsync(existing);
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                DeleteImageFile(product.ImageUrl);
                if (product.ProductImages != null)
                    foreach (var img in product.ProductImages)
                        DeleteImageFile(img.Url);
            }
            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMainImage(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            DeleteImageFile(product.ImageUrl);
            product.ImageUrl = null;
            await _productRepository.UpdateAsync(product);
            return RedirectToAction(nameof(Update), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubImage(int imageId, int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return NotFound();
            var image = product.ProductImages?.FirstOrDefault(i => i.Id == imageId);
            if (image != null)
            {
                DeleteImageFile(image.Url);
                _context.ProductImages.Remove(image);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Update), new { id = productId });
        }

        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(imagesFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
                await imageFile.CopyToAsync(fileStream);
            return "/images/" + uniqueFileName;
        }

        private void DeleteImageFile(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
