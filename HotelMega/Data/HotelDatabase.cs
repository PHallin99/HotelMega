using HotelMega.Models;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.Data;

public static class HotelDatabase {
    public static void MigrateAndSeed(AppDbContext context) {
        context.Database.Migrate();
        if (context.Rooms.Count() >= 4 || context.Customers.Count() >= 4) {
            return;
        }

        context.Rooms.AddRange(
                new Room(1) { RoomType = RoomType.Single },
                new Room(1) { RoomType = RoomType.Single },
                new Room(2) { RoomType = RoomType.Double },
                new Room(2) { RoomType = RoomType.Double });

        context.Customers.AddRange(
                new Customer("Petter", "Hallin"),
                new Customer("Ralle", "Karlsson"),
                new Customer("Kim", "Puotiniemi"),
                new Customer("Richard", "Chalk"));

        context.SaveChanges();
        AnsiConsole.MarkupLine("[green]Seeded Data![/]");
    }
}