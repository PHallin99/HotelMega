using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class AddCustomerScreen(Context context) : MenuScreen("Add New Customer", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        var firstName = AnsiConsole.Ask<string>("Customer first name:");
        var surName = AnsiConsole.Ask<string>("Customer surname:");

        using var dbContext = AppDbContextFactory.GetDbContext();
        CustomerService.AddCustomer(dbContext, new Customer(firstName, surName));
        AnsiConsole.MarkupLine($"[green]Added new customer {firstName} {surName} to the hotel database![/]");
        PauseForInput();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}