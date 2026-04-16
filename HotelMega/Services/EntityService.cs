using HotelMega.Data;

namespace HotelMega.Services;

public static class EntityService<T> where T : class {
    public static void Add(AppDbContext dbContext, T entity) {
        dbContext.Set<T>().Add(entity);
        dbContext.SaveChanges();
    }

    public static T Get(AppDbContext dbContext, int id) {
        return dbContext.Set<T>().Find(id)!;
    }

    public static List<T> GetAll(AppDbContext dbContext) {
        return dbContext.Set<T>().ToList();
    }
}