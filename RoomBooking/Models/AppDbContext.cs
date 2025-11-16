using Microsoft.EntityFrameworkCore;
using System.Data;

namespace RoomBooking.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet <RoomBookingModel> RoomBookings { get; set; }
    }
}
