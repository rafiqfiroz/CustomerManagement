using Microsoft.AspNetCore.Mvc;
using EcommercePlatform.Services;
using CustomerManagement.Filters;
using CustomerManagement.Services;
using CustomerManagement.DTOs;

namespace EcommercePlatform.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IAuthService _authService;

        public OrderController(IOrderService orderService, ICartService cartService, IAuthService authService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var currentUser = _authService.GetCurrentUser();
            var cart = await _cartService.GetCartAsync(currentUser.Id);

            if (cart == null || !cart.Items.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index", "Cart");
            }

            return View(new CheckoutDto());
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var currentUser = _authService.GetCurrentUser();

            try
            {
                var order = await _orderService.CreateOrderAsync(currentUser.Id, model);
                await _cartService.ClearCartAsync(currentUser.Id);

                TempData["Success"] = $"Order #{order.OrderNumber} created successfully!";
                return RedirectToAction(nameof(Confirmation), new { id = order.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        public async Task<IActionResult> MyOrders()
        {
            var currentUser = _authService.GetCurrentUser();
            var orders = await _orderService.GetUserOrdersAsync(currentUser.Id);
            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var result = await _orderService.CancelOrderAsync(id);
            if (result)
                TempData["Success"] = "Order cancelled successfully!";
            else
                TempData["Error"] = "Failed to cancel order";

            return RedirectToAction(nameof(MyOrders));
        }
    }
}