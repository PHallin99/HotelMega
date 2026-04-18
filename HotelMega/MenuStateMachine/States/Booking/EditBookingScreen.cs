using System.Reflection;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class EditBookingScreen(Context context) : MenuScreen("Edit Booking", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var bookings = dbContext.Bookings
                .Include(b => b.Room)
                .Include(b => b.Customer)
                .Where(b => !b.Deleted && b.CheckInDate == default && b.StartDate.Day >= DateTime.Now.Day).ToList();

        if (bookings.Count <= 0) {
            WriteNotFoundMarkup("booking");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }

        var selectedBooking = AnsiConsole.Prompt(new SelectionPrompt<Models.Booking>()
                .Title("Select a future booking booking to edit")
                .AddChoices(bookings)
                .UseConverter(b => $"Booking {b.Id} - Room {b.Room.Id} - {b.Customer.FirstName} {b.Customer.SurName} ({b.StartDate:yyyy-MM-dd} to {b.EndDate:yyyy-MM-dd})"));

        var property = AnsiConsole.Prompt(new SelectionPrompt<PropertyInfo>()
                .AddChoices(selectedBooking.GetType().GetProperties().Where(p =>
                        !p.Name.Contains("Id", StringComparison.OrdinalIgnoreCase) &&
                        !p.Name.Contains("Deleted", StringComparison.OrdinalIgnoreCase) &&
                        !p.Name.Contains("Invoices", StringComparison.CurrentCultureIgnoreCase) &&
                        !p.Name.Contains("CheckInDate", StringComparison.CurrentCultureIgnoreCase) &&
                        !p.Name.Contains("CheckOutDate", StringComparison.CurrentCultureIgnoreCase)))
                .UseConverter(r => {
                    switch (r.Name) {
                        case "Customer":
                            return $"{r.Name}: {selectedBooking.Customer.FirstName} {selectedBooking.Customer.SurName}";
                        case "Room":
                            return $"{r.Name}: Room {selectedBooking.Room.Id}";
                        default:
                            return $"{r.Name}: {r.GetValue(selectedBooking)}";
                    }
                }));

        switch (property.Name) {
            case "Room":
                var totalGuests = AnsiConsole.Ask<int>("Total guests:");
                var rooms = BookingService.GetAvailableRooms(dbContext, selectedBooking.StartDate, selectedBooking.EndDate, totalGuests);

                if (rooms.Count <= 0) {
                    AnsiConsole.MarkupLine("[yellow]No available rooms for the desired date and total guests! Try changing date. Max capacity (4 guests per booking)[/]");
                    StateSelection = StateTransitions[0];
                    base.RunState();
                }

                selectedBooking.Room = AnsiConsole.Prompt(new SelectionPrompt<Room>()
                        .Title("Select new available room")
                        .AddChoices(rooms)
                        .WrapAround()
                        .UseConverter(r => $"Room {r.Id} - {r.RoomType} ({(r.RoomType == RoomType.Single
                                ? "1 Bed plus 2 Possible Extra Beds"
                                : "2 Beds plus 2 Possible Extra Beds")})"));

                AnsiConsole.MarkupLine($"[green]Booking {selectedBooking.Id} now has Room : {selectedBooking.Room.Id}[/]");
                break;
            case "Customer":
                var customers = dbContext.Customers.Where(c => !c.Deleted).ToList();
                if (customers.Count <= 0) {
                    WriteNotFoundMarkup("customer");
                    PauseForInput();
                    StateSelection = StateTransitions[0];
                }

                selectedBooking.Customer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
                        .Title("Select new customer")
                        .WrapAround()
                        .AddChoices(customers)
                        .UseConverter(c => $"{c.FirstName} {c.SurName}"));

                dbContext.SaveChanges();
                AnsiConsole.MarkupLine("");
                AnsiConsole.MarkupLine($"[green]Booking {selectedBooking.Id} new customer: {selectedBooking.Customer.FirstName} {selectedBooking.Customer.SurName}[/]");
                break;
            case "StartDate":
                selectedBooking.StartDate = AnsiConsole.Prompt(new SelectionPrompt<DateTime>()
                        .Title("Select Check-in Date")
                        .AddChoices(Enumerable.Range(0, 14).Select(i => selectedBooking.StartDate.AddDays(i)).ToList())
                        .UseConverter(d => d.ToString("yyyy-MM-dd (ddd)")));


                AnsiConsole.MarkupLine($"[green]Booking {selectedBooking.Id} now has Start date: {selectedBooking.StartDate:yyyy-MMMM-dd:}[/]");
                break;
            case "EndDate":
                selectedBooking.StartDate = AnsiConsole.Prompt(new SelectionPrompt<DateTime>()
                        .Title("Select Check-in Date")
                        .AddChoices(Enumerable.Range(0, 14).Select(i => DateTime.Today.AddDays(i)).ToList())
                        .UseConverter(d => d.ToString("yyyy-MM-dd (ddd)")));

                AnsiConsole.MarkupLine($"[green]Booking {selectedBooking.Id} now has End date: {selectedBooking.EndDate:yyyy-MMMM-dd:}[/]");
                break;
        }

        PauseForInput();
        dbContext.SaveChanges();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}