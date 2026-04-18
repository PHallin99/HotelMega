using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class ViewBookingsScreen(Context context) : MenuScreen("View Bookings", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var bookings = dbContext.Bookings
                .Include(b => b.Customer)
                .Include(booking => booking.Room)
                .Where(b => !b.Deleted)
                .OrderBy(b => b.StartDate).ToList();

        if (bookings.Count == 0) {
            WriteNotFoundMarkup("booking");
        } else {
            UiHelpers.WriteBookingsTable(bookings);
        }

        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}