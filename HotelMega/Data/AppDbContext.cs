using HotelMega.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelMega.Data;

public class AppDbContext : DbContext {
    public AppDbContext() {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        
    }

    public DbSet<Room> Rooms { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
}