using HotelMega.Data;
using HotelMega.Models;

namespace HotelMega.Services;

public static class CustomerService {
    public static void AddCustomer(AppDbContext dbContext, Customer newCustomer) {
        EntityService<Customer>.Add(dbContext, newCustomer);
    }

    public static Customer GetCustomer(AppDbContext dbContext, int customerId) {
        return dbContext.Customers.First(c => c.Id == customerId);
    }

    public static Customer GetCustomer(AppDbContext dbContext, string firstName, string surName) {
        return dbContext.Customers.First(c => c.FirstName == firstName && c.SurName == surName);
    }

    public static ICollection<Customer> GetAllCustomers(AppDbContext dbContext) {
        return EntityService<Customer>.GetAll(dbContext);
    }

    public static void UpdateCustomer(AppDbContext dbContext, int customerId, Customer newCustomer) {
        var selectedCustomer = EntityService<Customer>.Get(dbContext, customerId);
        selectedCustomer.FirstName = newCustomer.FirstName;
        selectedCustomer.SurName = newCustomer.SurName;
        selectedCustomer.Deleted = newCustomer.Deleted;
        dbContext.SaveChanges();
    }

    public static void DeleteCustomer(AppDbContext dbContext, int customerId) {
        EntityService<Customer>.Get(dbContext, customerId).Deleted = true;
        dbContext.SaveChanges();
    }

    public static void DeleteCustomer(AppDbContext dbContext, Customer customer) {
        customer.Deleted = true;
        dbContext.SaveChanges();
    }
}