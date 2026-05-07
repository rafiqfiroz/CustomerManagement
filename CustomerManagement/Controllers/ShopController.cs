using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Services;
using CustomerManagement.Filters;

namespace CustomerManagement.Controllers
{
    [Authorize]
    public class ShopController : Controller
    {
        private readonly IProductService _productService;

        public ShopController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(int? categoryId, string search, int page = 1)
        {
            var products = await _productService.GetAllProductsAsync(categoryId, search);

            int pageSize = 12;
            var pagedProducts = products.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(products.Count() / (double)pageSize);
            ViewBag.SearchTerm = search;
            ViewBag.SelectedCategory = categoryId;

            return View(pagedProducts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}