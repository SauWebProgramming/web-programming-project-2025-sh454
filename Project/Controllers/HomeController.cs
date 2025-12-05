using Microsoft.AspNetCore.Mvc;
using SecondHandTrade.Repositories;
using SecondHandTrade.ViewModels;
using System.Threading.Tasks;

namespace SecondHandTrade.Controllers
{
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
            var products = await _productRepository.GetProductsWithCategoryAndUserAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search, [FromQuery] int? categoryId)
        {
            var products = await _productRepository.SearchProductsAsync(search, categoryId);
            var categories = await _categoryRepository.GetAllAsync();

            var viewModel = new ProductSearchViewModel
            {
                Products = products,
                Categories = categories,
                SearchTerm = search,
                CategoryId = categoryId
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepository.GetProductWithCategoryAndUserAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
