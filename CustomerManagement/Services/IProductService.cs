using CustomerManagement.DTOs;

namespace CustomerManagement.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync(int? categoryId = null, string searchTerm = null);
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto model);
        Task<bool> UpdateProductAsync(int id, CreateProductDto model);
        Task<bool> DeleteProductAsync(int id);
        Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync();
        Task<IEnumerable<ProductDto>> GetNewArrivalsAsync(int count = 8);
        Task<bool> UpdateStockAsync(int productId, int quantity);
    }
}