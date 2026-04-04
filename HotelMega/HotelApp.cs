using HotelMega.Data;

namespace HotelMega {
    public class HotelApp {
        public static void Start() {
            HotelDatabase.MigrateAndSeedData(AppDbContextFactory.GetDbContext());
        }
    }
}