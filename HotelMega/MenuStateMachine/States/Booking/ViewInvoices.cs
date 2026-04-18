using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class ViewInvoices(Context context) : MenuScreen("View Invoices", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var invoices = EntityService<Invoice>.GetAll(dbContext);
        if (invoices.Count <= 0) {
            AnsiConsole.MarkupLine("[red]No invoices was found![/] [yellow]Please book a customer to generate one![/]");
            StateSelection = StateTransitions[0];
            base.RunState();
        }
        
        AnsiConsole.MarkupLine("[green]All Invoices[/]");
        UiHelpers.WriteInvoicesTable(invoices);
        
        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}