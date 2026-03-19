using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tuan_3.Models;
using tuan_3.Repositories;
using tuan_3.Utility;

namespace tuan_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public HomeController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.ProductCount = products.Count();
            ViewBag.CategoryCount = categories.Count();
            return View();
        }
    }
}
