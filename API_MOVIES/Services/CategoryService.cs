using API_MOVIES.DAL.Models;
using API_MOVIES.DAL.Models.Dto;
using API_MOVIES.Repository.IRepository;
using API_MOVIES.Services.IServices;
using AutoMapper;

namespace API_MOVIES.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryCreateUpdateDto categoryCreateDto)
        {
            //Validar si la categoría ya existe
            var categoryExists = await _categoryRepository.CategoryExistsByNameAsync(categoryCreateDto.Name);
            if (categoryExists)
            {
                throw new InvalidOperationException($"Ya existe una categoría con el nombre {categoryCreateDto.Name}");
            }

            //Mapear el DTO a la entidad
            var category = _mapper.Map<Category>(categoryCreateDto);

            //Crear la categoria en el repositorio
            var categoryCreated = await _categoryRepository.CreateCategoryAsync(category);

            if (!categoryCreated)
            {
                throw new Exception("Ocurrio un error al crear la categoria");
            }

            //Mapear la entidad al DTO
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var isDeleted = await _categoryRepository.DeleteCategoryAsync(id);
            if (!isDeleted)
            {
                throw new Exception("Ocurrió un error al eliminar la categoría");
            }
            return isDeleted;
        }

        public async Task<ICollection<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _categoryRepository.GetCategoriesAsync();//se llama desde la capa repository
            return _mapper.Map<ICollection<CategoryDto>>(categories);//Mapeo de la lista de categorías a una lista de categorias DTO
        }

        public async Task<CategoryDto> GetCategoryAsync(int id)
        {
            var category = await GetCategoryByIdAsync(id);
            return _mapper.Map<CategoryDto>(category);//Mapeo la categoría
        }

        public async Task<CategoryDto> UpdateCategoryAsync(CategoryCreateUpdateDto dto, int id)
        {
            var existingCategory = await GetCategoryByIdAsync(id);

            var nameExist = await _categoryRepository.CategoryExistsByNameAsync(dto.Name);

            if (nameExist && !existingCategory.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Ya existe una categoría con el nombre de {dto.Name}");
            }

            // AutoMapper actualiza SOLO los campos del DTO
            _mapper.Map(dto, existingCategory);

            var updated = await _categoryRepository.UpdateCategoryAsync(existingCategory);

            if (!updated)
            {
                throw new Exception("Error al actualizar la categoría");
            }

            return _mapper.Map<CategoryDto>(existingCategory);
        }


        private async Task<Category> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetCategoryAsync(id);//se llama desde la capa repository
            if (category == null)
            {
                throw new InvalidOperationException($"No se encontró la categoría con ID: {id}");
            }
            return category;
        }
    }
}