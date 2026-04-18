using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class DeleteBookingScreen(Context context) : MenuScreen("Delete Booking", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var bookingsIncluded = dbContext.Bookings
            .Include(b => b.Customer)
            .Include(b => b.Room)
            .Where(b => !b.Deleted).ToList();

        if (bookingsIncluded.Count <= 0) {
            WriteNotFoundMarkup("booking");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }

        var selectedBooking = AnsiConsole.Prompt(new SelectionPrompt<Models.Booking>()
            .Title("Select a booking to delete. [yellow]You can only delete bookings who have had their guest checked out OR no not yet checked in![/] All bookings:")
            .AddChoices(bookingsIncluded)
            .UseConverter(b => $"Booking {b.Id} - Room {b.Room.Id} - {b.Customer.FirstName} {b.Customer.SurName} ({b.StartDate:yyyy-MM-dd} to {b.EndDate:yyyy-MM-dd})"));

        if (selectedBooking.CheckInDate != default && selectedBooking.CheckOutDate == default) {
            AnsiConsole.MarkupLine(
                $"[red] This booking has {selectedBooking.Customer.FirstName} {selectedBooking.Customer.SurName} currently checked into the room! Can't mark for deletion![/]\n[yellow]Check out guest first![/]");

            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }

        selectedBooking.Deleted = true;
        dbContext.SaveChanges();
        AnsiConsole.MarkupLine($"[green]Booking {selectedBooking.Id} for customer {selectedBooking.Customer.FirstName} was marked for deletion![/]");
        PauseForInput();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}