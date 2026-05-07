using CustomerManagement.DTOs;

namespace CustomerManagement.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto model);
        Task<CategoryDto> UpdateCategoryAsync(UpdateCategoryDto model);
        Task<bool> DeleteCategoryAsync(int id);
        Task<IEnumerable<CategoryDto>> GetActiveCategoriesAsync();
        Task<bool> CategoryExistsAsync(int id);
        Task<IEnumerable<CategoryDto>> GetSubCategoriesAsync(int parentId);
        Task<Dictionary<int, string>> GetCategoryHierarchyAsync();
    }
}