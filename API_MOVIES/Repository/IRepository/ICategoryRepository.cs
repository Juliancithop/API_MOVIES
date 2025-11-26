using API_MOVIES.DAL.Models;

namespace API_MOVIES.Repository.IRepository
{
    public interface ICategoryRepository//Es una interfaz
    {
        Task<ICollection<Category>> GetCategoriesAsync();//Me retorna una lista de categorias
        Task<Category> GetCategoryAsync(int id);//Me retorna una categoria por id
        Task<bool> CategoryExistsByIdAsync(int id);//Me dice si existe una categoría por su ID
        Task<bool> CategoryExistsByNameAsync(string name);//Me dice si existe una categoría por su Nombre
        Task<bool> CreateCategoryAsync(Category category);//Me crea una categoria
        Task<bool> UpdateCategoryAsync(Category category);//Me crea una categoria -- puedo actualizar el nombre y la fecha de actualización 
        Task<bool> DeleteCategoryAsync(int id);//Me elimina una categoria

    }
}