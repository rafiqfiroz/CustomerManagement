using AutoMapper;
using CustomerManagement.DTOs;
using CustomerManagement.Models;
using CustomerManagement.UnitOfWork;
using EcommercePlatform.Models;
using EcommercePlatform.Services;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICartService _cartService;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper, ICartService cartService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cartService = cartService;
        }

        public async Task<OrderDto> CreateOrderAsync(int userId, CheckoutDto checkoutDto)
        {
            try
            {
                // Get user's cart
                var cart = await _cartService.GetCartAsync(userId);
                if (cart == null || !cart.Items.Any())
                    throw new Exception("Cart is empty");

                // Generate order number
                var orderNumber = GenerateOrderNumber();

                // Calculate totals
                var subtotal = cart.TotalAmount;
                var tax = subtotal * 0.10m;
                var shippingCost = CalculateShippingCost(subtotal);
                var total = subtotal + tax + shippingCost;

                // Create order
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    Subtotal = subtotal,
                    Tax = tax,
                    ShippingCost = shippingCost,
                    TotalAmount = total,
                    Status = OrderStatus.Pending,
                    PaymentMethod = (PaymentMethod)checkoutDto.PaymentMethod,
                    IsPaid = false,
                    ShippingAddress = checkoutDto.ShippingAddress,
                    ShippingCity = checkoutDto.ShippingCity,
                    ShippingPostalCode = checkoutDto.ShippingPostalCode,
                    ShippingPhone = checkoutDto.ShippingPhone,
                    Notes = checkoutDto.Notes
                };

                await _unitOfWork.Orders.AddAsync(order);
                await _unitOfWork.CompleteAsync();

                // Create order items
                foreach (var item in cart.Items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    };

                    await _unitOfWork.OrderItems.AddAsync(orderItem);

                    // Update product stock
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                        _unitOfWork.Products.Update(product);
                    }
                }

                await _unitOfWork.CompleteAsync();

                return await GetOrderByIdAsync(order.Id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating order: {ex.Message}");
            }
        }

        public async Task<OrderDto> GetOrderByIdAsync(int orderId)
        {
            var order = await _unitOfWork.Orders.GetQueryable()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return null;

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _unitOfWork.Orders.GetQueryable()
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        // THIS IS THE METHOD THAT WAS MISSING - Make sure return type matches exactly
        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.Orders.GetQueryable()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
                if (order == null)
                    return false;

                order.Status = Enum.Parse<OrderStatus>(status);

                if (status == "Shipped")
                    order.ShippedAt = DateTime.Now;
                else if (status == "Delivered")
                    order.DeliveredAt = DateTime.Now;

                _unitOfWork.Orders.Update(order);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating order status: {ex.Message}");
            }
        }

        public async Task<bool> CancelOrderAsync(int orderId)
        {
            try
            {
                var order = await _unitOfWork.Orders.GetQueryable()
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                    return false;

                if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing)
                    throw new Exception("Cannot cancel order that is already shipped or delivered");

                order.Status = OrderStatus.Cancelled;

                // Restore product stock
                foreach (var item in order.OrderItems)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                        _unitOfWork.Products.Update(product);
                    }
                }

                _unitOfWork.Orders.Update(order);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error cancelling order: {ex.Message}");
            }
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";
        }

        private decimal CalculateShippingCost(decimal subtotal)
        {
            if (subtotal >= 500)
                return 0;
            else if (subtotal >= 200)
                return 50;
            else
                return 100;
        }
    }
}