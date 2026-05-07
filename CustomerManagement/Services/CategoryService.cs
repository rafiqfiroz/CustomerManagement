using AutoMapper;
using Microsoft.EntityFrameworkCore;
using CustomerManagement.DTOs;
using CustomerManagement.Models;
using CustomerManagement.UnitOfWork;

namespace CustomerManagement.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            try
            {
                var categories = await _unitOfWork.Categories.GetQueryable()
                    .Include(c => c.Products)
                    .Include(c => c.ParentCategory)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

                // Set product count for each category
                foreach (var categoryDto in categoryDtos)
                {
                    var category = categories.First(c => c.Id == categoryDto.Id);
                    categoryDto.ProductCount = category.Products?.Count ?? 0;
                    categoryDto.ParentCategoryName = category.ParentCategory?.Name;
                }

                return categoryDtos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting categories: {ex.Message}");
            }
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            try
            {
                var category = await _unitOfWork.Categories.GetQueryable()
                    .Include(c => c.Products)
                    .Include(c => c.ParentCategory)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                    return null;

                var categoryDto = _mapper.Map<CategoryDto>(category);
                categoryDto.ProductCount = category.Products?.Count ?? 0;
                categoryDto.ParentCategoryName = category.ParentCategory?.Name;

                return categoryDto;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting category: {ex.Message}");
            }
        }

        public async Task<IEnumerable<CategoryDto>> GetActiveCategoriesAsync()
        {
            try
            {
                var categories = await _unitOfWork.Categories.GetQueryable()
                    .Where(c => c.IsActive)
                    .Include(c => c.Products)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

                foreach (var categoryDto in categoryDtos)
                {
                    var category = categories.First(c => c.Id == categoryDto.Id);
                    categoryDto.ProductCount = category.Products?.Count ?? 0;
                }

                return categoryDtos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting active categories: {ex.Message}");
            }
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto model)
        {
            try
            {
                // Check if category with same name exists
                var existingCategory = await _unitOfWork.Categories.FirstOrDefaultAsync(c => c.Name == model.Name);
                if (existingCategory != null)
                    throw new Exception("A category with this name already exists");

                var category = _mapper.Map<Category>(model);
                category.CreatedAt = DateTime.Now;
                category.IsActive = true;

                // Validate parent category if specified
                if (model.ParentCategoryId.HasValue)
                {
                    var parentCategory = await _unitOfWork.Categories.GetByIdAsync(model.ParentCategoryId.Value);
                    if (parentCategory == null)
                        throw new Exception("Parent category not found");

                    // Prevent circular reference
                    if (parentCategory.ParentCategoryId == category.Id)
                        throw new Exception("Cannot create circular category reference");
                }

                await _unitOfWork.Categories.AddAsync(category);
                await _unitOfWork.CompleteAsync();

                return _mapper.Map<CategoryDto>(category);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating category: {ex.Message}");
            }
        }

        public async Task<CategoryDto> UpdateCategoryAsync(UpdateCategoryDto model)
        {
            try
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(model.Id);
                if (category == null)
                    throw new Exception("Category not found");

                // Check if another category with same name exists
                var existingCategory = await _unitOfWork.Categories.FirstOrDefaultAsync(c => c.Name == model.Name && c.Id != model.Id);
                if (existingCategory != null)
                    throw new Exception("A category with this name already exists");

                // Validate parent category if specified
                if (model.ParentCategoryId.HasValue)
                {
                    // Cannot set parent to itself
                    if (model.ParentCategoryId.Value == category.Id)
                        throw new Exception("Cannot set a category as its own parent");

                    var parentCategory = await _unitOfWork.Categories.GetByIdAsync(model.ParentCategoryId.Value);
                    if (parentCategory == null)
                        throw new Exception("Parent category not found");

                    // Prevent circular reference
                    if (parentCategory.ParentCategoryId == category.Id)
                        throw new Exception("Cannot create circular category reference");
                }

                _mapper.Map(model, category);
                _unitOfWork.Categories.Update(category);
                await _unitOfWork.CompleteAsync();

                return _mapper.Map<CategoryDto>(category);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating category: {ex.Message}");
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _unitOfWork.Categories.GetQueryable()
                    .Include(c => c.Products)
                    .Include(c => c.SubCategories)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                    throw new Exception("Category not found");

                // Check if category has products
                if (category.Products != null && category.Products.Any())
                {
                    throw new Exception("Cannot delete category with associated products. Remove or reassign products first.");
                }

                // Check if category has subcategories
                if (category.SubCategories != null && category.SubCategories.Any())
                {
                    throw new Exception("Cannot delete category with subcategories. Delete or reassign subcategories first.");
                }

                _unitOfWork.Categories.Delete(category);
                await _unitOfWork.CompleteAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting category: {ex.Message}");
            }
        }

        public async Task<bool> CategoryExistsAsync(int id)
        {
            return await _unitOfWork.Categories.AnyAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<CategoryDto>> GetSubCategoriesAsync(int parentId)
        {
            try
            {
                var categories = await _unitOfWork.Categories.GetQueryable()
                    .Where(c => c.ParentCategoryId == parentId && c.IsActive)
                    .Include(c => c.Products)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

                foreach (var categoryDto in categoryDtos)
                {
                    var category = categories.First(c => c.Id == categoryDto.Id);
                    categoryDto.ProductCount = category.Products?.Count ?? 0;
                }

                return categoryDtos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting subcategories: {ex.Message}");
            }
        }

        public async Task<Dictionary<int, string>> GetCategoryHierarchyAsync()
        {
            try
            {
                var categories = await _unitOfWork.Categories.GetQueryable()
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                var hierarchy = new Dictionary<int, string>();

                foreach (var category in categories)
                {
                    hierarchy[category.Id] = GetCategoryPath(category, categories);
                }

                return hierarchy;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting category hierarchy: {ex.Message}");
            }
        }

        private string GetCategoryPath(Category category, List<Category> allCategories)
        {
            var path = category.Name;
            var current = category;

            while (current.ParentCategoryId.HasValue)
            {
                var parent = allCategories.FirstOrDefault(c => c.Id == current.ParentCategoryId.Value);
                if (parent != null)
                {
                    path = parent.Name + " > " + path;
                    current = parent;
                }
                else
                {
                    break;
                }
            }

            return path;
        }
    }
}