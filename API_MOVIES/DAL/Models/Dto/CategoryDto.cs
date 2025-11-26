using System.ComponentModel.DataAnnotations;

namespace API_MOVIES.DAL.Models.Dto
{
    public class CategoryDto
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [MaxLength(100, ErrorMessage = "El número máximo de caracteres es de 100")]
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }
}