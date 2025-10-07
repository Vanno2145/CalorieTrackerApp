using CalorieTrackerApp.Models;
using Microsoft.EntityFrameworkCore; 

namespace CalorieTrackerApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

       
        
        public DbSet<Product> Products { get; set; }
       
        public DbSet<Dish> Dishes { get; set; }

        
    }
}