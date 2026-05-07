using AutoMapper;
using CustomerManagement.DTOs;
using CustomerManagement.UnitOfWork;
using EcommercePlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommercePlatform.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CartService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CartDto> GetCartAsync(int userId)
        {
            var cart = await _unitOfWork.Carts.GetQueryable()
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CreatedAt = DateTime.Now };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.CompleteAsync();
            }

            var cartDto = new CartDto
            {
                Id = cart.Id,
                TotalAmount = cart.TotalAmount,
                TotalItems = cart.TotalItems,
                Items = cart.CartItems?.Select(ci => new CartItemDto
                {
                    Id = ci.Id,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    ProductImage = ci.Product.ImageUrl,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice,
                    TotalPrice = ci.TotalPrice
                }).ToList() ?? new List<CartItemDto>()
            };

            return cartDto;
        }

        public async Task<bool> AddToCartAsync(int userId, int productId, int quantity)
        {
            try
            {
                var product = await _unitOfWork.Products.GetByIdAsync(productId);
                if (product == null || product.StockQuantity < quantity)
                    return false;

                var cart = await _unitOfWork.Carts.GetQueryable()
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                {
                    cart = new Cart { UserId = userId, CreatedAt = DateTime.Now };
                    await _unitOfWork.Carts.AddAsync(cart);
                    await _unitOfWork.CompleteAsync();
                }

                var existingItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == productId);

                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                    existingItem.UnitPrice = product.Price;
                    _unitOfWork.CartItems.Update(existingItem);
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = productId,
                        Quantity = quantity,
                        UnitPrice = product.Price,
                        AddedAt = DateTime.Now
                    };
                    await _unitOfWork.CartItems.AddAsync(cartItem);
                }

                await _unitOfWork.CompleteAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding to cart: {ex.Message}");
            }
        }

        public async Task<bool> UpdateCartItemAsync(int userId, int cartItemId, int quantity)
        {
            try
            {
                var cartItem = await _unitOfWork.CartItems.GetQueryable()
                    .Include(ci => ci.Cart)
                    .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

                if (cartItem == null)
                    return false;

                if (quantity <= 0)
                {
                    _unitOfWork.CartItems.Delete(cartItem);
                }
                else
                {
                    cartItem.Quantity = quantity;
                    _unitOfWork.CartItems.Update(cartItem);
                }

                await _unitOfWork.CompleteAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating cart: {ex.Message}");
            }
        }

        public async Task<bool> RemoveFromCartAsync(int userId, int cartItemId)
        {
            try
            {
                var cartItem = await _unitOfWork.CartItems.GetQueryable()
                    .Include(ci => ci.Cart)
                    .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

                if (cartItem == null)
                    return false;

                _unitOfWork.CartItems.Delete(cartItem);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error removing from cart: {ex.Message}");
            }
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            try
            {
                var cart = await _unitOfWork.Carts.GetQueryable()
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart != null && cart.CartItems != null)
                {
                    foreach (var item in cart.CartItems.ToList())
                    {
                        _unitOfWork.CartItems.Delete(item);
                    }
                    await _unitOfWork.CompleteAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error clearing cart: {ex.Message}");
            }
        }

        public async Task<int> GetCartItemCountAsync(int userId)
        {
            var cart = await _unitOfWork.Carts.GetQueryable()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return cart?.TotalItems ?? 0;
        }
    }
}   