using CustomerManagement.DTOs;

namespace CustomerManagement.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<IEnumerable<ProductDto>> GetLowStockProductsAsync();
        Task<IEnumerable<OrderDto>> GetPendingOrdersAsync();
    }
}