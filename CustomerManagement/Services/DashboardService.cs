using AutoMapper;
using CustomerManagement.DTOs;
using CustomerManagement.Models;
using CustomerManagement.UnitOfWork;
using EcommercePlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalCustomers = await _unitOfWork.Customers.CountAsync();
            var totalProducts = await _unitOfWork.Products.CountAsync(p => p.IsActive);
            var totalOrders = await _unitOfWork.Orders.CountAsync();

            var totalRevenue = await _unitOfWork.Orders.GetQueryable()
                .Where(o => o.Status == OrderStatus.Delivered)
                .SumAsync(o => o.TotalAmount);

            var pendingOrders = await _unitOfWork.Orders.GetQueryable()
                .CountAsync(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Processing);

            var lowStockProducts = await _unitOfWork.Products.GetQueryable()
                .CountAsync(p => p.StockQuantity < 10 && p.IsActive);

            var recentOrders = await _unitOfWork.Orders.GetQueryable()
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .Select(o => new RecentOrderDto
                {
                    OrderId = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.User.FullName,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status.ToString(),
                    OrderDate = o.OrderDate
                })
                .ToListAsync();

            return new DashboardStatsDto
            {
                TotalCustomers = totalCustomers,
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                PendingOrders = pendingOrders,
                LowStockProducts = lowStockProducts,
                RecentOrders = recentOrders
            };
        }

        public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync()
        {
            var products = await _unitOfWork.Products.GetQueryable()
                .Where(p => p.StockQuantity < 10 && p.IsActive)
                .Include(p => p.Category)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<OrderDto>> GetPendingOrdersAsync()
        {
            var orders = await _unitOfWork.Orders.GetQueryable()
                .Where(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Processing)
                .Include(o => o.User)
                .OrderBy(o => o.OrderDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }
    }
}