using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Filters;
using CustomerManagement.Services;
using CustomerManagement.DTOs;

namespace CustomerManagement.Controllers  // Fixed namespace
{
    [Authorize("Admin")]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ICategoryService _categoryService;  // Add this

        public AdminController(IProductService productService, IOrderService orderService, ICategoryService categoryService)
        {
            _productService = productService;
            _orderService = orderService;
            _categoryService = categoryService;
        }

        // Product Management
        public async Task<IActionResult> Products()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        public async Task<IActionResult> CreateProduct()
        {
            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto model)
        {
            if (ModelState.IsValid)
            {
                await _productService.CreateProductAsync(model);
                TempData["Success"] = "Product created successfully!";
                return RedirectToAction(nameof(Products));
            }
            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            return View(model);
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, CreateProductDto model)
        {
            if (ModelState.IsValid)
            {
                await _productService.UpdateProductAsync(id, model);
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction(nameof(Products));
            }
            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productService.DeleteProductAsync(id);
            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Products));
        }

        // Order Management
        public async Task<IActionResult> Orders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            await _orderService.UpdateOrderStatusAsync(orderId, status);
            TempData["Success"] = $"Order status updated to {status}!";
            return RedirectToAction(nameof(Orders));
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        // Category Management
        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto model)
        {
            if (ModelState.IsValid)
            {
                await _categoryService.CreateCategoryAsync(model);
                TempData["Success"] = "Category created successfully!";
                return RedirectToAction(nameof(Categories));
            }
            return View(model);
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound();

            var updateModel = new UpdateCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ParentCategoryId = category.ParentCategoryId,
                IsActive = category.IsActive
            };

            return View(updateModel);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(int id, UpdateCategoryDto model)
        {
            if (id != model.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _categoryService.UpdateCategoryAsync(model);
                TempData["Success"] = "Category updated successfully!";
                return RedirectToAction(nameof(Categories));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                TempData["Success"] = "Category deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Categories));
        }

        // Dashboard
        public async Task<IActionResult> Dashboard()
        {
            return RedirectToAction("Index", "Dashboard");
        }
    }
}