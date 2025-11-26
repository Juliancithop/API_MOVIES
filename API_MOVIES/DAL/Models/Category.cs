using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace API_MOVIES.DAL.Models
{
    public class Category:AuditBase
    {
        [Required]
        [Display(Name="Nombre de la Categoria")]
        public string Name { get; set; }
    }
}
