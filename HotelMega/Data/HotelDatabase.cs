using HotelMega.Models;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.Data;

public static class HotelDatabase {
    public static void MigrateAndSeed(AppDbContext context) {
        if (context.Rooms.Count() < 4 && context.Customers.Count() < 4) {
            context.Rooms.AddRange(new Room(1), new Room(1), new Room(2), new Room(2));
            context.Customers.AddRange(
                new Customer("Petter", "Hallin"), 
                new Customer("Ralle", "Karlsson"), 
                new Customer("Kim", "Puotiniemi"),
                new Customer("Richard", "Chalk"));
            context.SaveChanges();
            AnsiConsole.MarkupLine("[green]Seeded Data![/]");
        }

        context.Database.Migrate();
    }
}