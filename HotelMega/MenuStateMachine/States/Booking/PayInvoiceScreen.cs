using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class PayInvoiceScreen(Context context) : MenuScreen("Pay Invoice", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var bookings = dbContext.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Invoice)
                .Where(b => !b.Invoice.IsPaid && !b.Deleted).ToList();

        if (bookings.Count <= 0) {
            AnsiConsole.MarkupLine("[yellow]No unpaid invoices were found within paying deadline![/]");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }

        AnsiConsole.Prompt(new SelectionPrompt<Models.Booking>()
                        .Title("Select invoice to pay")
                        .WrapAround()
                        .AddChoices(bookings)
                        .UseConverter(b => $"{b.Invoice.Price} SEK | Deadline day: {b.Invoice.PayDeadline:yyyy-MM-dd} | Customer: {b.Customer.FirstName} {b.Customer.SurName}"))
                .Invoice.IsPaid = true;

        AnsiConsole.MarkupLine("[green]Invoice was paid![/]");
        dbContext.SaveChanges();
        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}