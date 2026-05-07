using Microsoft.AspNetCore.Mvc;
using EcommercePlatform.Services;
using CustomerManagement.Filters;
using CustomerManagement.Services;

namespace EcommercePlatform.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IAuthService _authService;

        public CartController(ICartService cartService, IAuthService authService)
        {
            _cartService = cartService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = _authService.GetCurrentUser();
            var cart = await _cartService.GetCartAsync(currentUser.Id);
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var currentUser = _authService.GetCurrentUser();
            var result = await _cartService.AddToCartAsync(currentUser.Id, productId, quantity);

            if (result)
            {
                TempData["Success"] = "Product added to cart!";
            }
            else
            {
                TempData["Error"] = "Failed to add product to cart";
            }

            return RedirectToAction("Details", "Product", new { id = productId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var currentUser = _authService.GetCurrentUser();
            await _cartService.UpdateCartItemAsync(currentUser.Id, cartItemId, quantity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var currentUser = _authService.GetCurrentUser();
            await _cartService.RemoveFromCartAsync(currentUser.Id, cartItemId);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetCartCount()
        {
            var currentUser = _authService.GetCurrentUser();
            var count = await _cartService.GetCartItemCountAsync(currentUser.Id);
            return Json(new { count });
        }
    }
}