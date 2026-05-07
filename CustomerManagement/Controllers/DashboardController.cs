using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Services;
using CustomerManagement.DTOs;  // Changed from EcommercePlatform.DTOs
using CustomerManagement.Filters;

namespace CustomerManagement.Controllers
{
    [Authorize("Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _dashboardService.GetDashboardStatsAsync();
            return View(stats);
        }

        public async Task<IActionResult> LowStock()
        {
            var products = await _dashboardService.GetLowStockProductsAsync();
            return View(products);
        }

        public async Task<IActionResult> PendingOrders()
        {
            var orders = await _dashboardService.GetPendingOrdersAsync();
            return View(orders);
        }
    }
}