using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class AddCustomerScreen(Context context) : MenuScreen("Add Customer Screen", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        var firstName = AnsiConsole.Ask<string>("Customer first name:");
        var surName = AnsiConsole.Ask<string>("Customer surname:");

        CustomerService.AddCustomer(AppDbContextFactory.GetDbContext(), new Customer(firstName, surName));
        AnsiConsole.MarkupLine($"[green]Added new customer {firstName} {surName} to the hotel database![/]");
        AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
        Console.ReadKey(false);
        AnsiConsole.Clear();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}