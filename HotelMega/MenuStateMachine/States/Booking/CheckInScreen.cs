using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class CheckInScreen(Context context) : MenuScreen("Check In Guest", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var notCheckedInBookings = dbContext.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .Where(b => b.CheckInDate == default && b.StartDate.Day <= DateTime.Today.Day).ToList();

        if (notCheckedInBookings.Count <= 0) {
            AnsiConsole.Clear();
            UiHelpers.DrawHeader();
            AnsiConsole.MarkupLine("[yellow]No bookings available for check-in today! You maybe wanted to book a room today.[/]");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }

        var selectedBooking = AnsiConsole.Prompt(new SelectionPrompt<Models.Booking>()
            .Title("Select Booking to Check In")
            .AddChoices(notCheckedInBookings)
            .UseConverter(b => $"Booking {b.Id} - Room {b.Room.Id} - {b.Customer.FirstName} {b.Customer.SurName} ({b.StartDate:yyyy-MM-dd} to {b.EndDate:yyyy-MM-dd})"));

        BookingService.CheckIn(dbContext, selectedBooking.Id);
        AnsiConsole.MarkupLine($"[green]Guest {selectedBooking.Customer.FirstName} {selectedBooking.Customer.SurName} checked in to Room {selectedBooking.Room.Id}![/]");
        AnsiConsole.MarkupLine($"[grey]Time: {DateTime.Now:yyyy-MM-dd HH:mm}[/]");
        AnsiConsole.MarkupLine("Updated room:");
        UiHelpers.WriteBookingTable(selectedBooking);
        PauseForInput();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}