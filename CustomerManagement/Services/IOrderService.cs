using CustomerManagement.DTOs;

namespace CustomerManagement.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(int userId, CheckoutDto checkoutDto);
        Task<OrderDto> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId);
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();  // Return type is Task<IEnumerable<OrderDto>>
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<bool> CancelOrderAsync(int orderId);
    }
}