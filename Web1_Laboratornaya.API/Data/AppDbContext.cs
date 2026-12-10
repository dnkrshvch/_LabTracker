using Microsoft.EntityFrameworkCore;
using Web1_Laboratornaya.Domain.Entities;

namespace Web1_Laboratornaya.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}