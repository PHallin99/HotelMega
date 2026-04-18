using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class CheckOutScreen(Context context) : MenuScreen("Check Out Guest", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var bookings = dbContext.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .Include(b => b.Invoice)
                .Where(b => b.CheckInDate != default && b.CheckOutDate == default)
                .ToList();

        if (bookings.Count <= 0) {
            AnsiConsole.Clear();
            UiHelpers.DrawHeader();
            AnsiConsole.MarkupLine("[yellow]No bookings available for check-out today. Double check the current bookings.[/]");
            PauseForInput();

            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }

        var selectedBooking = AnsiConsole.Prompt(new SelectionPrompt<Models.Booking>()
                .Title("Select Booking to Check Out")
                .AddChoices(bookings)
                .UseConverter(b => $"Booking {b.Id} - Room {b.Room.Id} - {b.Customer.FirstName} {b.Customer.SurName} (Checked in: {b.CheckInDate:yyyy-MM-dd HH:mm})"));

        BookingService.CheckOut(dbContext, selectedBooking.Id);
        AnsiConsole.MarkupLine($"[green]Guest {selectedBooking.Customer.FirstName} {selectedBooking.Customer.SurName} checked out of Room {selectedBooking.Room.Id}![/]");
        AnsiConsole.MarkupLine($"[grey]Time: {DateTime.Now:yyyy-MM-dd HH:mm}[/]");
        PauseForInput();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}