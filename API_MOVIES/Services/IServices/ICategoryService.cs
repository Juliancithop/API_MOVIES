using API_MOVIES.DAL.Models.Dto;

namespace API_MOVIES.Services.IServices
{
    public interface ICategoryService
    {

        Task<ICollection<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto> GetCategoryAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateUpdateDto categoryDto);
        Task<CategoryDto> UpdateCategoryAsync(CategoryCreateUpdateDto categoryDto, int id);
        Task<bool> DeleteCategoryAsync(int id);
    }
}