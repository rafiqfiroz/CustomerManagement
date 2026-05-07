using CustomerManagement.DTOs;
using CustomerManagement.Filters;
using CustomerManagement.Services;  // Changed from EcommercePlatform.Services
using EcommercePlatform.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Controllers  // Changed from EcommercePlatform.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: Product/Index
        public async Task<IActionResult> Index(int? categoryId, string search = "", int page = 1)
        {
            var products = await _productService.GetAllProductsAsync(categoryId, search);

            // Pagination logic
            int pageSize = 12;
            var pagedProducts = products.Skip((page - 1) * pageSize).Take(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(products.Count() / (double)pageSize);
            ViewBag.SearchTerm = search;
            ViewBag.SelectedCategory = categoryId;

            return View(pagedProducts);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: Product/Featured
        public async Task<IActionResult> Featured()
        {
            var products = await _productService.GetFeaturedProductsAsync();
            return View(products);
        }

        // GET: Product/NewArrivals
        public async Task<IActionResult> NewArrivals()
        {
            var products = await _productService.GetNewArrivalsAsync(12);
            return View(products);
        }
    }
}