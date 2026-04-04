using Microsoft.EntityFrameworkCore;

namespace HotelMega.Data;

public static class HotelDatabase {
    public static void MigrateAndSeedData(AppDbContext context) {
        context.Database.Migrate();
    }
}