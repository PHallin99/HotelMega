using Microsoft.EntityFrameworkCore;

namespace HotelMega.Data;

public class AppDbContext : DbContext {
    public AppDbContext() {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        
    }

    public DbSet<Room> Rooms { get; set; }
}