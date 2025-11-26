using API_MOVIES.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace API_MOVIES.DAL
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Movie> Movies { get; set; }
    }

}
