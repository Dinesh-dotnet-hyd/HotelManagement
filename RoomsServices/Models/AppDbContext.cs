using Microsoft.EntityFrameworkCore;

namespace RoomsServices.Models
{
    public class AppDbContext : DbContext
    {
         public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Room> rooms {  get; set; }
    }
}
