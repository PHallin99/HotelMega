using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class BookRoomScreen(Context context) : MenuScreen("Book Room", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        var dbContext = AppDbContextFactory.GetDbContext();
        var customers = dbContext.Customers.Where(c => !c.Deleted).ToList();
        if (customers.Count == 0) {
            AnsiConsole.MarkupLine("[red]No customers available. Please add a customer first![/]");
            AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
            Console.ReadKey(false);
            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }

        var selectedCustomer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
            .Title("Select Customer")
            .AddChoices(customers)
            .UseConverter(c => $"{c.FirstName} {c.SurName}"));

        var startDate = AnsiConsole.Prompt(new SelectionPrompt<DateTime>()
            .Title("Select Check-in Date")
            .AddChoices(Enumerable.Range(0, 14).Select(i => DateTime.Today.AddDays(i)).ToList())
            .UseConverter(d => d.ToString("yyyy-MM-dd (ddd)")));

        var endDate = AnsiConsole.Prompt(new SelectionPrompt<DateTime>()
            .Title("Select Check-out Date")
            .AddChoices(Enumerable.Range(0, 30).Select(i => startDate.AddDays(i)).Where(d => d > startDate).ToList())
            .UseConverter(d => d.ToString("yyyy-MM-dd (ddd)")));

        var availableRooms = BookingService.GetAvailableRooms(dbContext, startDate, endDate);
        if (availableRooms.Count == 0) {
            AnsiConsole.MarkupLine("[yellow]No rooms available for the selected dates.[/]");
            AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
            Console.ReadKey(false);
            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }

        var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
            .Title("Select Room")
            .AddChoices(availableRooms)
            .UseConverter(r => $"Room {r.Id} - {r.RoomType} ({r.Beds} beds)"));

        BookingService.CreateBooking(dbContext, selectedRoom, selectedCustomer, startDate, endDate);

        AnsiConsole.MarkupLine($"[green]Booking created for {selectedCustomer.FirstName} {selectedCustomer.SurName} in Room {selectedRoom.Id}![/]");
        AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
        Console.ReadKey(false);
        AnsiConsole.Clear();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}