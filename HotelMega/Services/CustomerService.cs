using HotelMega.Data;
using HotelMega.Models;

namespace HotelMega.Services;

public static class CustomerService {
    public static void AddCustomer(AppDbContext dbContext, Customer newCustomer) {
        dbContext.Customers.Add(newCustomer);
        dbContext.SaveChanges();
    }

    public static Customer GetCustomer(AppDbContext dbContext, int customerId) {
        return dbContext.Customers.First(c => c.Id == customerId);
    }

    public static Customer GetCustomer(AppDbContext dbContext, string firstName, string surName) {
        return dbContext.Customers.First(c => c.FirstName == firstName && c.SurName == surName);
    }

    public static ICollection<Customer> GetAllCustomers(AppDbContext dbContext) {
        return dbContext.Customers.ToList();
    }

    public static void UpdateCustomer(AppDbContext dbContext, int customerId, Customer newCustomer) {
        var selectedCustomer = dbContext.Customers.First(c => c.Id == customerId);
        selectedCustomer.FirstName = newCustomer.FirstName;
        selectedCustomer.SurName = newCustomer.SurName;
        selectedCustomer.Deleted = newCustomer.Deleted;
        dbContext.SaveChanges();
    }

    public static void DeleteCustomer(AppDbContext dbContext, int customerId) {
        dbContext.Customers.First(c => c.Id == customerId).Deleted = true;
        dbContext.SaveChanges();
    }
}