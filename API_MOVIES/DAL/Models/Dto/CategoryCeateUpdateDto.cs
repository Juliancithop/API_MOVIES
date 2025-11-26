using System.ComponentModel.DataAnnotations;

namespace API_MOVIES.DAL.Models.Dto
{
    public class CategoryCreateUpdateDto
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [MaxLength(100, ErrorMessage = "El número máximo de caracteres es de 100")]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}