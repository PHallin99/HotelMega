using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class ReactivateBookingScreen(Context context) : MenuScreen("Reactivate Booking", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var softDeletedBookings = dbContext.Bookings
            .Include(b => b.Room)
            .Include(b => b.Customer)
            .Where(b => b.Deleted).ToList();

        if (softDeletedBookings.Count <= 0) {
            WriteNotFoundMarkup("soft-deleted booking");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }

        var selectedBooking = AnsiConsole.Prompt(new SelectionPrompt<Models.Booking>()
            .Title("Select a booking marked for deletion to reactivate")
            .AddChoices(softDeletedBookings)
            .UseConverter(b => $"Booking {b.Id} - Room {b.Room.Id} - {b.Customer.FirstName} {b.Customer.SurName} ({b.StartDate:yyyy-MM-dd} to {b.EndDate:yyyy-MM-dd})"));

        selectedBooking.Deleted = false;
        dbContext.SaveChanges();
        AnsiConsole.MarkupLine($"[green]Reactivated booking by {selectedBooking.Customer.FirstName} {selectedBooking.Customer.SurName} for room ID: {selectedBooking.Room.Id}![/]");
        PauseForInput();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}