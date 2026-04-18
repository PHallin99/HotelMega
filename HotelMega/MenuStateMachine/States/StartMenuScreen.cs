using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.MenuStateMachine.States.Booking;
using HotelMega.MenuStateMachine.States.CustomerCrud;
using HotelMega.MenuStateMachine.States.RoomCrud;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States;

public class StartMenuScreen(Context context) : MenuScreen("Main Menu", context), IState {
    public override void EnterState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var cancelledBookings = BookingService.CancelExpiredBooking(dbContext);
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated(cancelledBookings > 0
                ? (FormattableString)$"[red]Cancelled {cancelledBookings} bookings! Invoices not paid on time.[/]"
                : (FormattableString)$"[green]No late invoices![/]");

        StateTransitions = [
                new BookingRegisterScreen(Context),
                new RoomRegisterScreen(Context),
                new CustomerRegisterScreen(Context),
                new HardDeleteScreen(Context),
                new ExitAppScreen(Context),
        ];

        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}