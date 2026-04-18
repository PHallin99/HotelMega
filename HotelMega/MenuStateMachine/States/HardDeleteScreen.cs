using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States;

public class HardDeleteScreen(Context context) : MenuScreen("Hard Delete Everything Marked For Deletion", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new StartMenuScreen(Context)];
    }

    public override void RunState() {
        if (AnsiConsole.Confirm("Are you sure you want to hard delete everything marked for deletion?", false)) {
            using var dbContext = AppDbContextFactory.GetDbContext();
            var deletedBookings = 0;
            var deletedCustomers = 0;
            var deletedInvoices = 0;
            var deletedRooms = 0;
            foreach (var booking in dbContext.Bookings.Where(b => b.Deleted)) {
                deletedBookings++;
                dbContext.Bookings.Remove(booking);
            }

            foreach (var customer in dbContext.Customers.Where(c => c.Deleted)) {
                deletedCustomers++;
                dbContext.Customers.Remove(customer);
            }

            foreach (var invoice in dbContext.Invoices.Where(i => i.Deleted)) {
                deletedInvoices++;
                dbContext.Invoices.Remove(invoice);
            }

            foreach (var room in dbContext.Rooms.Where(r => r.Deleted)) {
                deletedRooms++;
                dbContext.Rooms.Remove(room);
            }

            dbContext.SaveChanges();
            AnsiConsole.MarkupLine($"[red]Deleted: {deletedBookings} Bookings | {deletedCustomers} Customers | {deletedInvoices} Invoices | {deletedRooms} Rooms[/]");
        } else {
            AnsiConsole.MarkupLine("[green]Nothing was deleted from database![/]");
        }

        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}